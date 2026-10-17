using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Client;
using SmartMeter.Server.Configuration;
using SmartMeter.Server.Meters;
using SmartMeter.Server.Readings;
using SmartMeter.Server.Messages;
using SmartMeter.Server.Storage;

namespace SmartMeter.Server.Mqtt;

public sealed class MqttListener(
    IOptions<MqttSettings> settings,
    ReadingDispatcher dispatcher,
    MeterRegistry registry,
    IMeterRepository repository,
    TimeProvider clock,
    ILogger<MqttListener> logger) : BackgroundService
{
    private readonly MqttSettings _settings = settings.Value;
    private readonly MqttFactory _factory = new();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var client = _factory.CreateMqttClient();

        client.ApplicationMessageReceivedAsync += e => OnMessageAsync(e, stoppingToken);
        client.DisconnectedAsync += e =>
        {
            if (!stoppingToken.IsCancellationRequested && e.ClientWasConnected)
                logger.LogError(e.Exception, "Lost connection to broker {Host}:{Port} ({Reason})",
                    _settings.Host, _settings.Port, e.Reason);
            return Task.CompletedTask;
        };

        var options = BuildClientOptions();
        var reconnectDelay = TimeSpan.FromSeconds(Math.Max(1, _settings.ReconnectDelaySeconds));

        // Reconnect loop: if the broker is down or restarts, keep retrying until the host shuts down.
        while (!stoppingToken.IsCancellationRequested)
        {
            if (!client.IsConnected)
            {
                try
                {
                    await client.ConnectAsync(options, stoppingToken);
                    await SubscribeAsync(client, stoppingToken);
                    logger.LogInformation("Connected to broker {Host}:{Port}, listening on {Readings} and {Status}",
                        _settings.Host, _settings.Port, Topics.ReadingsSubscription, Topics.StatusSubscription);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    logger.LogError("Cannot connect to broker {Host}:{Port}: {Error}. Retrying in {Delay}s",
                        _settings.Host, _settings.Port, ex.Message, reconnectDelay.TotalSeconds);
                }
            }

            try
            {
                await Task.Delay(reconnectDelay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        if (client.IsConnected)
            await client.DisconnectAsync(new MqttClientDisconnectOptionsBuilder().Build(), CancellationToken.None);
    }

    private MqttClientOptions BuildClientOptions()
    {
        var builder = new MqttClientOptionsBuilder()
            .WithTcpServer(_settings.Host, _settings.Port)
            .WithClientId(_settings.ClientId)
    
            .WithCleanSession(false)
            .WithKeepAlivePeriod(TimeSpan.FromSeconds(30));

        if (!string.IsNullOrEmpty(_settings.Username))
            builder.WithCredentials(_settings.Username, _settings.Password);

        if (_settings.UseTls)
            builder.WithTlsOptions(tls => tls.UseTls());

        return builder.Build();
    }

    private async Task SubscribeAsync(IMqttClient client, CancellationToken cancellationToken)
    {
        var subscribe = _factory.CreateSubscribeOptionsBuilder()
            .WithTopicFilter(f => f.WithTopic(Topics.ReadingsSubscription).WithAtLeastOnceQoS())
            .WithTopicFilter(f => f.WithTopic(Topics.StatusSubscription).WithAtLeastOnceQoS())
            .Build();

        await client.SubscribeAsync(subscribe, cancellationToken);
    }

    private async Task OnMessageAsync(MqttApplicationMessageReceivedEventArgs e, CancellationToken stoppingToken)
    {
        var topic = e.ApplicationMessage.Topic;
        var payload = e.ApplicationMessage.PayloadSegment.ToArray();
        var receivedAt = clock.GetUtcNow();

        if (!Topics.TryParse(topic, out var meterId, out var kind))
        {
            logger.LogWarning("Ignoring message on unexpected topic {Topic}", topic);
            return;
        }

        switch (kind)
        {
            case "readings":
                // Awaiting here means the broker ack waits until the reading is queued.
                await dispatcher.EnqueueAsync(new IncomingMessage(topic, payload, receivedAt), stoppingToken);
                break;

            case "status":
                await HandleStatusAsync(meterId, payload, receivedAt, stoppingToken);
                break;

            default:
                logger.LogWarning("Ignoring message on unexpected topic {Topic}", topic);
                break;
        }
    }

    private async Task HandleStatusAsync(
        string meterId, byte[] payload, DateTimeOffset receivedAt, CancellationToken cancellationToken)
    {
        MeterStatus? status;
        try
        {
            status = MessageJson.Deserialize<MeterStatus>(payload);
        }
        catch (JsonException ex)
        {
            logger.LogWarning("Malformed status message from {MeterId}: {Error}", meterId, ex.Message);
            return;
        }

        if (status is null)
            return;

        registry.SetState(meterId, status.State, receivedAt);
        await repository.RecordClientSeenAsync(meterId, receivedAt, cancellationToken);

        if (status.State == MeterConnectionState.Online)
            logger.LogInformation("Meter {MeterId} connected", meterId);
        else
            logger.LogWarning("Meter {MeterId} went offline", meterId);
    }
}
