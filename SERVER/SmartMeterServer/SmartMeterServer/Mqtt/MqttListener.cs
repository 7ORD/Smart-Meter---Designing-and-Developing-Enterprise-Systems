using MQTTnet;
using MQTTnet.Protocol;
using SmartMeterServer.Billing;
using SmartMeterServer.Messages;
using System.Text.Json;

namespace SmartMeterServer.Mqtt;


/*
 Connects to MQTT broker and subscribes meter readings.

 */

public class MqttListener
{
    private readonly string _host;
    private readonly int _port;
    private readonly IMqttClient _client;

    private readonly BillService _billService;
    public MqttListener(string host, int port, BillService billService)
    {
        _host = host;
        _port = port;
        _client = new MqttClientFactory().CreateMqttClient();
        _billService = billService;

        // Whenever a message arrives, MQTTnet will call OnMessageReceivedAsync.
        _client.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;
    }


    // async - async lets it wait without freezing the whole program
    //Task - just means it will finish any work later
    public async Task StartAsync()
    {

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(_host, _port)
            .WithClientId("smartmeter-server")
            .Build();

        // Connect and wait for broker to answer first.
        await _client.ConnectAsync(options);
        Console.WriteLine($"Connected to broker at {_host}:{_port}");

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
                // Handle Readings Through the billing service to calculate a bill
                _billService.HandleReading(reading);
            }
        }
        catch (JsonException)
        {
            Console.WriteLine($"Message on {topic} is not valid JSON: {json}");
        }

        return Task.CompletedTask;
    }
}
