using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using SmartMeterServer.Data;
using SmartMeterServer.Messages;

namespace SmartMeterServer.Billing;

public class BillService(ConcurrentDictionary<string, ClientMeter> clientStore, IReadingRepository readingRepository)
{
     ConcurrentDictionary<string, ClientMeter> _clientStore = clientStore;
     IReadingRepository _readingRepository = readingRepository;
     ConcurrentBag<Guid> _receivedGuids = [];


    public void HandleReading(MeterReading meterReading)
    {
        string meterId = meterReading.MeterId;
        // Check if received reading has already been received, if it has, do nothing
        // TEST: Check two meter readings with the same GUID are not handled twice
        if (alreadyReceived(meterReading.ReadingId))
        {
            Console.WriteLine("Duplicate reading received");
            return;
        }
        // Check if meter already exists in the ClientStore
        if (!_clientStore.ContainsKey(meterId))
        {
            // If not, add it to store and generate readings - generating them here will mean each first time connection of a client will generate readings
            // meter ids should probably be hard coded in the client code
            Console.WriteLine($"New meter recorded: {meterId}");
            // Create Client with initial mock readings
            ClientMeter newClient  = new(meterId, _readingRepository.GetAllById(meterId));
            Console.WriteLine(newClient.GetLatestReading());
            _clientStore[meterId] = newClient;
        }

        // Add Reading to the ClientMeter in the ClientStore
        // TEST: Ensure the last reading in the list of readings is the same as the received reading
        _clientStore[meterId].AddReading(meterReading);
        
        // Calculate Bill
            // Calculate usage from this reading and previous reading
        // Send Bill back to meter
        Console.WriteLine(meterReading);

        // Record GUID as received as last step incase error occurs in processing
        _receivedGuids.Add(meterReading.ReadingId);
    }

    private bool alreadyReceived(Guid readingGuid)
    {
        return _receivedGuids.Contains(readingGuid);
    }
}