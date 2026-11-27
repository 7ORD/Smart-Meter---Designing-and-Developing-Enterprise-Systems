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
using SmartMeterServer.Processors;

Console.WriteLine("[INFO] Smart Meter Server is running...");

// Get configuration and build settings for MQTT
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();

// Get the version of the MQTTnet library
var mqttVersion = typeof(MqttClientFactory).Assembly.GetName().Version;
Console.WriteLine($"[INFO] MQTTnet Version: {mqttVersion}");

// Get pricing values
var billingSettings = new BillingSettings();
await billingSettings.InitSettings(); // Grab values for the bill calculation formula
Console.WriteLine(
    $"[INFO] Pulled data from API - Unit Price: {billingSettings.UnitRate}, Standing Charge: {billingSettings.StandingCharge} Billing Period: {billingSettings.BillingPeriod}"
    );

// Create the clientStore, billService, MockReadingRepository and various channels
var clientStore = new ConcurrentDictionary<string, ClientMeter>();
IReadingRepository mockReadingRepository = new MockReadingRepository();

var registrations = Channel.CreateUnbounded<RegisterMessage>();
var registrationService = new RegistrationService(clientStore, mockReadingRepository);

var readings = Channel.CreateUnbounded<MeterReading>(); // Channel docs: https://learn.microsoft.com/en-us/dotnet/core/extensions/channels#consumer-apis
var billService = new BillService(clientStore, billingSettings);


var mqttSettings = config.GetSection("Mqtt").Get<MqttSettings>()
    ?? throw new InvalidOperationException("[ERROR] appsettings.json has no \"Mqtt\" section.");

// Connect to the broker running in Docker and start listening for readings.
// Create the mqttClient that will be used for both Listener and Publisher
var client = new MqttClientFactory().CreateMqttClient();
var options = new MqttClientOptionsBuilder()
     .WithTcpServer(mqttSettings.Host, mqttSettings.Port)
     .WithClientId(mqttSettings.ClientId)
     .WithCredentials(mqttSettings.Username, mqttSettings.Password)
     .Build();

// Check for any exceptions when trying to use the client for the listener/publisher
try
{
    // Connect and wait for broker to answer first.
    // MQTTnet doesn't raise an error when the broker refuses a login,
    // so check the result ourselves and stop with a clear message.
    var connectResult = await client.ConnectAsync(options);
    if (connectResult.ResultCode != MqttClientConnectResultCode.Success)
    {
        Console.WriteLine($"[ERROR] The broker refused the login for '{mqttSettings.Username}' ({connectResult.ResultCode}). Check the username and password.");
        Console.WriteLine("[ERROR] Exiting.");
        Environment.Exit(1);
    }
    Console.WriteLine($"[INFO] Connected to broker at {mqttSettings.Host}:{mqttSettings.Port} as {mqttSettings.Username}");
}
catch (Exception ex) when (ex is MQTTnet.Exceptions.MqttCommunicationException or MQTTnet.Exceptions.MqttClientNotConnectedException)
{
    Console.WriteLine("[ERROR] Failed to connect to the broker. Ensure broker is running.");
    Console.WriteLine("[ERROR] Exiting.");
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
    // Run the RegistrationProcessor to process incoming registrations
    var registrationTask = new RegistrationProcessor(registrations, registrationService, publisher).StartAsync(stop.Token);

    // Run the ReadingProcessor to process incoming readings
    var readingsTask = new ReadingProcessor(readings, billService, publisher).StartAsync(stop.Token);

    // Simulate alerts using the alert service
    var alertTask = alertService.StartAsync(stop.Token);

    await Task.WhenAll(registrationTask, readingsTask, alertTask);
}

catch (OperationCanceledException)
{

}

await listener.StopAsync();
readings.Writer.Complete();