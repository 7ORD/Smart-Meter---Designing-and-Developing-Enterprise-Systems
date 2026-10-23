using SmartMeterServer.Messages;
using MQTTnet;

Console.WriteLine("Smart Meter Server is running...");

// Get the version of the MQTTnet library
var mqttVersion = typeof(MqttClientFactory).Assembly.GetName().Version;
Console.WriteLine($"MQTTnet Version: {mqttVersion}");

// Quick check of the message format: build a reading, turn it into JSON, then back again.
var sample = new MeterReading(Guid.NewGuid(), "meter-001", DateTimeOffset.UtcNow, 1234.567m);

var json = MessageJson.Serialize(sample);
Console.WriteLine($"Topic: {Topics.Readings(sample.MeterId)}");
Console.WriteLine($"JSON:  {json}");

var readBack = MessageJson.Deserialize<MeterReading>(json);
Console.WriteLine($"Read back: {readBack}");