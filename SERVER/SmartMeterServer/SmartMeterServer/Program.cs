using SmartMeterServer.Mqtt;
using MQTTnet;
using SmartMeterServer.Billing;
using System.Collections.Concurrent;
using SmartMeterServer.Data;
using Microsoft.Extensions.Configuration;


Console.WriteLine("Smart Meter Server is running...");

// Get the version of the MQTTnet library
var mqttVersion = typeof(MqttClientFactory).Assembly.GetName().Version;
Console.WriteLine($"MQTTnet Version: {mqttVersion}");


var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

var mqttSettings = config.GetSection("Mqtt").Get<MqttSettings>()
    ?? throw new InvalidOperationException("appsettings.json has no \"Mqtt\" section.");

// Create the clientStore and billService and MockReadingRepository
var clientStore = new ConcurrentDictionary<string, ClientMeter>();
IReadingRepository mockReadingRepository = new MockReadingRepository();

// Get pricing values
var billingSettings = new BillingSettings();
await billingSettings.InitSettings();

Console.WriteLine(
    $"Pulled data from API - Unit Price: {billingSettings.UnitRate}, Standing Charge: {billingSettings.StandingCharge} Billing Period: {billingSettings.BillingPeriod}"
    );

var billService = new BillService(clientStore, mockReadingRepository, billingSettings);

// Connect to the broker running in Docker and start listening for readings.
var listener = new MqttListener(mqttSettings, billService);
await listener.StartAsync();

// Keep running until Ctrl+C is pressed.
Console.WriteLine("Press Ctrl+C to stop.");
var stop = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;   // don't kill the program instantly...
    stop.Cancel();     // ...let it finish below instead
};

try
{
    await Task.Delay(Timeout.Infinite, stop.Token);
}
catch (OperationCanceledException)
{
  
}

await listener.StopAsync();