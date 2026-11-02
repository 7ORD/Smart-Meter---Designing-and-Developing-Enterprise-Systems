using MQTTnet;
using MQTTnet.Protocol;
using SmartMeterServer.Messages;
using System.Text.Json;
using System.Threading.Channels;

namespace SmartMeterServer.Mqtt;


/*
 Connects to MQTT broker and subscribes meter readings.

 */

public class MqttListener
{
    private readonly IMqttClient _client;

    // Channel to capture readings
    private readonly ChannelWriter<MeterReading> _readings;
    public MqttListener(IMqttClient client, ChannelWriter<MeterReading> readings)
    {
        _client = client;
        _readings = readings;

        // Whenever a message arrives, MQTTnet will call OnMessageReceivedAsync.
        _client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;
    }


    // async - async lets it wait without freezing the whole program
    //Task - just means it will finish any work later
    public async Task StartAsync()
    {


        //Asks broker  to send all messages on the topic "meters/+/readings" to this client
        var subscribeOptions = new MqttClientSubscribeOptionsBuilder()
            .WithTopicFilter(Topics.AllReadings, MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        await _client.SubscribeAsync(subscribeOptions);
        Console.WriteLine($"Listening for readings on {Topics.AllReadings}");
    }


    /// Disconnects from the broker cleanly, so it knows this client left on purpose.

    public async Task StopAsync()
    {
        if (_client.IsConnected)
        {
            await _client.DisconnectAsync(new MqttClientDisconnectOptionsBuilder().Build());
            Console.WriteLine("Disconnected from broker");
        }
    }


    /// Runs every time the broker delivers a message to this client.

    private Task OnMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        var topic = e.ApplicationMessage.Topic;


        var json = e.ApplicationMessage.ConvertPayloadToString().TrimStart('\uFEFF');

        try
        {
            var reading = MessageJson.Deserialize<MeterReading>(json);

            if (reading is null)
            {
                Console.WriteLine($"Empty message on {topic}");
            }
            else
            {
                // Add the reading to the readings channel
                _readings.TryWrite(reading);
            }
        }
        catch (JsonException)
        {
            Console.WriteLine($"Message on {topic} is not valid JSON: {json}");
        }
        catch (Exception ex ) // Catches non-json related exceptions
        {
           Console.WriteLine($"Error listening to broker message: {ex.Message}"); 
        }

        return Task.CompletedTask;
    }
}
