using SmartMeterServer.Mqtt;
using MQTTnet;
using SmartMeterServer.Billing;
using System.Collections.Concurrent;
using SmartMeterServer.Data;
using Microsoft.Extensions.Configuration;
using System.Threading.Channels;
using SmartMeterServer.Messages;

Console.WriteLine("Smart Meter Server is running...");

// Get the version of the MQTTnet library
var mqttVersion = typeof(MqttClientFactory).Assembly.GetName().Version;
Console.WriteLine($"MQTTnet Version: {mqttVersion}");

// Get pricing values
var billingSettings = new BillingSettings();
await billingSettings.InitSettings(); // Grab values for the bill calculation formula
Console.WriteLine(
    $"Pulled data from API - Unit Price: {billingSettings.UnitRate}, Standing Charge: {billingSettings.StandingCharge} Billing Period: {billingSettings.BillingPeriod}"
    );

// Create the clientStore, billService, MockReadingRepository and readings channel
var clientStore = new ConcurrentDictionary<string, ClientMeter>();
IReadingRepository mockReadingRepository = new MockReadingRepository();
var readings = Channel.CreateUnbounded<MeterReading>(); // Channel docs: https://learn.microsoft.com/en-us/dotnet/core/extensions/channels#consumer-apis
var billService = new BillService(clientStore, mockReadingRepository, billingSettings);

// Get configuration and build settings for MQTT
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();

var mqttSettings = config.GetSection("Mqtt").Get<MqttSettings>()
    ?? throw new InvalidOperationException("appsettings.json has no \"Mqtt\" section.");

// Connect to the broker running in Docker and start listening for readings.
// Create the mqttClient that will be used for both Listener and Publisher
var client = new MqttClientFactory().CreateMqttClient();
var options = new MqttClientOptionsBuilder()
     .WithTcpServer(mqttSettings.Host, mqttSettings.Port)
     .WithClientId(mqttSettings.ClientId)
     .WithCredentials(mqttSettings.Username, mqttSettings.Password)
     .Build();

// Connect and wait for broker to answer first.
// MQTTnet doesn't raise an error when the broker refuses a login,
// so check the result ourselves and stop with a clear message.
var connectResult = await client.ConnectAsync(options);
if (connectResult.ResultCode != MqttClientConnectResultCode.Success)
{
    Console.WriteLine($"The broker refused the login for '{mqttSettings.Username}' ({connectResult.ResultCode}). Check the username and password.");
    return;
}
Console.WriteLine($"Connected to broker at {mqttSettings.Host}:{mqttSettings.Port} as {mqttSettings.Username}");

// Setup Listener
var listener = new MqttListener(client, readings);
await listener.StartAsync();

// Setup Publisher
var publisher = new MqttPublisher(client);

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

            // Publish bill messages to the 'bills/{meterId} topic
            await publisher.PublishAsync($"bills/{billMessage.MeterId}", billMessageJson);
        }
        // TODO: More detailed exception handling and errors
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling reading: {ex.Message}");
        }
    }
}

catch (OperationCanceledException)
{

}

await listener.StopAsync();
readings.Writer.Complete();