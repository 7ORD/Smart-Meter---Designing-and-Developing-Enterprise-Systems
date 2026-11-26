using MQTTnet;

namespace SmartMeterServer.Mqtt;

public class MqttPublisher
{
    private readonly IMqttClient _client;

    public MqttPublisher(IMqttClient client)
    {
        _client = client;
    }

    // Publishes messages to mosquitto
    public Task PublishAsync(string topic, string payload, CancellationToken ct = default) => _client.PublishStringAsync(topic,payload, cancellationToken: ct);
    
    // Publishes an ApplicationMessage to mosquitto, so we can use extra features
    public Task PublishAsync(MqttApplicationMessage message, CancellationToken ct = default) => _client.PublishAsync(message, ct);
}