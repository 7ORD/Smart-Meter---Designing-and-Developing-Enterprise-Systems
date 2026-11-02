using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using SmartMeterServer.Data;
using SmartMeterServer.Messages;

namespace SmartMeterServer.Billing;

public class BillService(ConcurrentDictionary<string, ClientMeter> clientStore, IReadingRepository readingRepository, BillingSettings billingSettings)
{
     ConcurrentDictionary<string, ClientMeter> _clientStore = clientStore;
     IReadingRepository _readingRepository = readingRepository;
     ConcurrentBag<Guid> _receivedGuids = [];

     BillingSettings settings = billingSettings;


    public BillMessage? HandleReading(MeterReading meterReading)
    {
        string meterId = meterReading.MeterId;
        // Check if received reading has already been received, if it has, do nothing
        // TEST: Check two meter readings with the same GUID are not handled twice
        if (alreadyReceived(meterReading.ReadingId))
        {
            Console.WriteLine("Duplicate reading received");
            return null;
        }
        // Check if meter already exists in the ClientStore
        if (!_clientStore.ContainsKey(meterId))
        {
            // If not, add it to store and generate readings - generating them here will mean each first time connection of a client will generate readings
            // meter ids should probably be hard coded in the client code
            Console.WriteLine($"New meter recorded: {meterId}");

            // Create Client with initial mock readings
            // TODO: Confirm the best way to handle mock readings. At the moment they are generated in response to a client sending a reading
            // TODO: Which in testing has shown to cause negative bill amounts
            ClientMeter newClient  = new(meterId, _readingRepository.GetAllById(meterId));
            Console.WriteLine(newClient.GetLatestReading());
            _clientStore[meterId] = newClient;
        }

        // Add Reading to the ClientMeter in the ClientStore
        // TEST: Ensure the last reading in the list of readings is the same as the received reading
        _clientStore[meterId].AddReading(meterReading);
        
        // Calculate a bill from the usage between readings and
        // Create a bill message to be published to mosquitto
        var bill = CalculateBill(_clientStore[meterId]);
        // Console.WriteLine($"MeterID: {meterId} Bill: {CalculateBill(_clientStore[meterId])}");
        var billMessage = new BillMessage(Guid.NewGuid(), meterId, DateTimeOffset.Now,  bill);
   
        // Record GUID as received as last step incase error occurs in processing
        _receivedGuids.Add(meterReading.ReadingId);

        return billMessage;
    }

    private bool alreadyReceived(Guid readingGuid)
    {
        return _receivedGuids.Contains(readingGuid);
    }

    private decimal CalculateBill(ClientMeter clientMeter)
    {
        // TEST: Test the calculation with mock values
        var usage = clientMeter.GetLatestUsage();
        // Total Cost = (kWh Used × Unit Rate) + (Daily Standing Charge × Number of Days)
        // https://www.electricitybillcalculator.com/
        // Console.WriteLine($"({usage} * {settings.UnitRate}) + ({settings.StandingCharge} * {settings.BillingPeriod})");
        // Calculated in pennies and converted to pounds
        return ((usage * settings.UnitRate) + (settings.StandingCharge * settings.BillingPeriod)) / 100;
    }

}