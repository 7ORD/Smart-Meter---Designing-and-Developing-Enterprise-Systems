using System.Collections.Concurrent;
using SmartMeterServer.Billing;
using SmartMeterServer.Messages;
using SmartMeterServer.Mqtt;

namespace SmartMeterServer.Alerts;

public class AlertService(ConcurrentDictionary<string, ClientMeter> clientStore, TimeSpan interval, MqttPublisher publisher)
{
    // Holds the clients to send the alerts to
     ConcurrentDictionary<string, ClientMeter> _clientStore = clientStore;
     TimeSpan _interval = interval;
     MqttPublisher _publisher = publisher;
    // Simulated Alert Timer loop
    // Generates an alert every {interval} seconds, and publishes to the alert topic, using the clientstore to determine which clients are connected
    public async Task StartAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(_interval);
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                var alert = new AlertMessage(DateTimeOffset.Now, "ALERT!! Problem with electricty grid detected");
                if (alert != null)
                    Console.WriteLine("Sending Grid Alert");
                    await PublishAlert(_publisher, alert);
            }
        }
        catch (OperationCanceledException)
        {
            
        }
    }



    // Publish an alert to the topic
    public async Task PublishAlert(MqttPublisher publisher, AlertMessage alert)
    {
        foreach (ClientMeter client in _clientStore.Values)
        {
            var topic = Topics.Alerts(client.GetClientId());
            var alertJson = MessageJson.Serialize<AlertMessage>(alert);
            await publisher.PublishAsync(topic, alertJson);
        }
    }
}