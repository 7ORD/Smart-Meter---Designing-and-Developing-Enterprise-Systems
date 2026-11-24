using SmartMeterServer.Mqtt;
using MQTTnet;
using SmartMeterServer.Billing;
using System.Collections.Concurrent;
using SmartMeterServer.Data;
using Microsoft.Extensions.Configuration;
using System.Threading.Channels;
using SmartMeterServer.Messages;
using SmartMeterServer.Registration;
using MQTTnet.Protocol;
using SmartMeterServer.Alerts;
using MQTTnet.Diagnostics.Logger;

Console.WriteLine("Smart Meter Server is running...");

// Get configuration and build settings for MQTT
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

// Get the version of the MQTTnet library
var mqttVersion = typeof(MqttClientFactory).Assembly.GetName().Version;
Console.WriteLine($"MQTTnet Version: {mqttVersion}");

// Get pricing values
var billingSettings = new BillingSettings();
await billingSettings.InitSettings(); // Grab values for the bill calculation formula
Console.WriteLine(
    $"Pulled data from API - Unit Price: {billingSettings.UnitRate}, Standing Charge: {billingSettings.StandingCharge} Billing Period: {billingSettings.BillingPeriod}"
    );

// Create the clientStore, billService, MockReadingRepository and various channels
var clientStore = new ConcurrentDictionary<string, ClientMeter>();
IReadingRepository mockReadingRepository = new MockReadingRepository();

var registrations = Channel.CreateUnbounded<RegisterMessage>();
var registrationService = new RegistrationService(clientStore, mockReadingRepository);

var readings = Channel.CreateUnbounded<MeterReading>(); // Channel docs: https://learn.microsoft.com/en-us/dotnet/core/extensions/channels#consumer-apis
var billService = new BillService(clientStore, mockReadingRepository, billingSettings);


var mqttSettings = config.GetSection("Mqtt").Get<MqttSettings>()
    ?? throw new InvalidOperationException("appsettings.json has no \"Mqtt\" section.");

// Connect to the broker running in Docker and start listening for readings.
// Create the mqttClient that will be used for both Listener and Publisher
var client = new MqttClientFactory().CreateMqttClient();
var options = new MqttClientOptionsBuilder()
     .WithTcpServer(mqttSettings.Host, mqttSettings.Port)
     .WithClientId(mqttSettings.ClientId)
     .Build();

// Check for any exceptions when trying to use the client for the listener/publisher
try
{
    // Connect and wait for broker to answer first.
    await client.ConnectAsync(options);
    Console.WriteLine($"Connected to broker at {mqttSettings.Host}:{mqttSettings.Port}");
}
catch (Exception ex) when (ex is MQTTnet.Exceptions.MqttCommunicationException or MQTTnet.Exceptions.MqttClientNotConnectedException)
{
    Console.WriteLine("Failed to connect to the broker. Ensure broker is running.");
    Console.WriteLine("Exiting.");
    Environment.Exit(1);
}

// Setup Listener
var listener = new MqttListener(client, readings, registrations);
await listener.StartAsync();

// Setup Publisher
var publisher = new MqttPublisher(client);

// Setup Alerts Service
int alertGenerationInterval = config.GetValue<int>("Alerts:AlertGenerationInterval");
var interval = TimeSpan.FromSeconds(alertGenerationInterval);
var alertService = new AlertService(clientStore, interval, publisher);

// Keep running until Ctrl+C is pressed.
Console.WriteLine("Press Ctrl+C to stop.");
var stop = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;   // don't kill the program instantly...
    stop.Cancel();     // ...let it finish below instead
};

// Loop over the Readings channel and process any readings into bills
// Then publish the bills to mosquitto
try
{
    // Loop that handles the logic for registrations in the registration channel
    // It is a Task, so that it runs alongside the readings channel
    var registrationTask = Task.Run(async () => {
        await foreach (var registration in registrations.Reader.ReadAllAsync(stop.Token))
    {
        try
        {
            var historyMessage = registrationService.HandleRegistration(registration); 
            if (historyMessage is null) // Incase there was an issue with handling the readings or a duplicate reading has been processed
            {
                continue;
            }
            var historyMessageJson = MessageJson.Serialize<HistoryMessage>(historyMessage);

            // Publish bill messages to the 'meters/{meterId}/bill topic
            // Use the ApplicationMessageBuilder so the message can have the RetainFlag
            // docs: https://github.com/dotnet/MQTTnet/wiki/Client#publishing-messages
            var message = new MqttApplicationMessageBuilder()
            .WithTopic(Topics.History(historyMessage.MeterId))
            .WithPayload(historyMessageJson)
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .WithRetainFlag()
            .Build();

            await publisher.PublishAsync(message);
        }
        // TODO: More detailed exception handling and errors
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling registration: {ex.Message}");
        }
    }
    });


    // Loop that handles the logic for readings in the reading channel
    // It is a Task, so that it runs alongside the registrations channel
    var readingsTask = Task.Run(async () => {
    await foreach (var reading in readings.Reader.ReadAllAsync(stop.Token))
    {
        try
        {
            var billMessage = billService.HandleReading(reading); 
            if (billMessage is null) // Incase there was an issue with handling the readings or a duplicate reading has been processed
            {
                continue;
            }
            var billMessageJson = MessageJson.Serialize<BillMessage>(billMessage);

            // Publish bill messages to the 'meters/{meterId}/bill topic
            await publisher.PublishAsync(Topics.Bill(billMessage.MeterId), billMessageJson);
        }
        // TODO: More detailed exception handling and errors
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling reading: {ex.Message}");
        }
    }
    });

    // Simulate alerts
    var alertTask = alertService.StartAsync(stop.Token);
    await alertTask;

    await Task.WhenAll(registrationTask, readingsTask);
}

catch (OperationCanceledException)
{

}

await listener.StopAsync();
readings.Writer.Complete();