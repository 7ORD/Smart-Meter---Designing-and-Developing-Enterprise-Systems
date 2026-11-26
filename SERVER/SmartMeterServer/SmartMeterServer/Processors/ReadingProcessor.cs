using System.Threading.Channels;
using SmartMeterServer.Billing;
using SmartMeterServer.Messages;
using SmartMeterServer.Mqtt;

namespace SmartMeterServer.Processors;

public class ReadingProcessor(Channel<MeterReading> readings, BillService billService, MqttPublisher publisher)
{

     public async Task StartAsync(CancellationToken ct)
    {
        // Loop that handles the logic for readings in the reading channel
        // It is a Task, so that it runs alongside the registrations channel
        await foreach (var reading in readings.Reader.ReadAllAsync(ct))
        {
            try
            {
                var billMessage = billService.HandleReading(reading); 
                if (billMessage is null) // Incase there was an issue with handling the readings or a duplicate reading has been processed
                {
                    Console.WriteLine("[ERROR] bill message is null");
                    continue;
                }
                var billMessageJson = MessageJson.Serialize<BillMessage>(billMessage);

                // Publish bill messages to the 'meters/{meterId}/bill topic
                await publisher.PublishAsync(Topics.Bill(billMessage.MeterId), billMessageJson, ct);
            }
            catch (KeyNotFoundException)
                {
                    // Handled within HandleReading
                }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error handling reading: {ex.Message}");
            }
        }
    }
}