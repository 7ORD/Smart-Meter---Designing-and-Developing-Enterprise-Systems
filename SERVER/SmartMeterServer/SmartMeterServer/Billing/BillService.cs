using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using SmartMeterServer.Data;
using SmartMeterServer.Messages;

namespace SmartMeterServer.Billing;

public class BillService(ConcurrentDictionary<string, ClientMeter> clientStore, BillingSettings billingSettings)
{
     ConcurrentDictionary<string, ClientMeter> _clientStore = clientStore;
     ConcurrentDictionary<string, byte> _unregisteredClients = new();
     ConcurrentBag<Guid> _receivedGuids = [];
     BillingSettings settings = billingSettings;

    public BillMessage? HandleReading(MeterReading meterReading)
    {
        string meterId = meterReading.MeterId;
        // Check if received reading timestamp is older than the last received timestamp
        // TEST: Readings that are out of order (older timestamp than latest reading) are not added to the reading list
        if (outOfOrder(meterReading))
        {
            Console.WriteLine($"[WARNING] Received out of order timestamp for {meterReading.MeterId}. Ignoring reading.");
            return null;
        }

        // Check if received reading has already been received, if it has, do nothing
        // TEST: Check two meter readings with the same GUID are not handled twice
        if (alreadyReceived(meterReading.ReadingId))
        {
            Console.WriteLine("[WARNING] Duplicate reading received");
            return null;
        }
        // Check if meter has not been registered and isn't present in the clientStore
        if (!clientAlreadyExists(meterId))
        {
            // Log a message when an unregistered client tries to send a reading, and ignore the readings that it sends
            // A production ready solution could request registration from the unregistered client
            if (_unregisteredClients.TryAdd(meterId, 0))
            {
                Console.WriteLine($"[WARNING] Received reading from unregistered client {meterId}. Ignoring readings until it registers ");
            }
                return null;
        } else
        {
            // Try and remove it from the list of unregistered clients if it is in the store and was previously added to the list
            _unregisteredClients.TryRemove(meterId, out _);
        }

        // Check whether the received reading is not smaller than the previous 
        if (meterReading.Kwh < _clientStore[meterId].GetLatestReading()?.Kwh)
        {
            Console.WriteLine($"[WARNING] Received reading that is lower than previous. Ignoring reading.");
            return null;
        }

        // Add Reading to the ClientMeter in the ClientStore
        // TEST: Ensure the last reading in the list of readings is the same as the received reading
        _clientStore[meterId].AddReading(meterReading);
        
        // Calculate a bill from the usage between readings and
        // Create a bill message to be published to mosquitto
        var bill = CalculateBill(_clientStore[meterId]);
        // Console.WriteLine($"MeterID: {meterId} Bill: {CalculateBill(_clientStore[meterId])}");
        var billMessage = new BillMessage(Guid.NewGuid(), meterId, DateTimeOffset.Now, bill);
   
        // Record GUID as received as the last step incase error occurs in processing
        _receivedGuids.Add(meterReading.ReadingId);

        return billMessage;
    }

    private bool clientAlreadyExists(string meterId)
    {
        return _clientStore.ContainsKey(meterId);
    }

    private bool outOfOrder(MeterReading meterReading)
    {
        // If it's the first time a client is sending a reading, it can't be out of order and there is nothing to compare it to, so return false
        if (!clientAlreadyExists(meterReading.MeterId))
        {
            return false;
        }

        var latestClientReading = _clientStore[meterReading.MeterId].GetLatestReading();
        return meterReading.Timestamp < latestClientReading?.Timestamp;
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