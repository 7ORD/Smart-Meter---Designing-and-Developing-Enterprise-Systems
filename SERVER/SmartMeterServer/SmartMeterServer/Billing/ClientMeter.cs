// AL: This can possibly be removed if meters are stored as their IDs from the readings?
// AL: This might be overcomplicating - A dictionary with key:MeterId value:List<Readings> might be enough?

using SmartMeterServer.Messages;

namespace SmartMeterServer.Billing;
class ClientMeter
{
    private string clientId; //readonly?
    List<MeterReading> readingsList;
    MeterReading latestReading;

    public ClientMeter(string clientId)
    {
        this.clientId = clientId;
    }
    
    // This constructor can be used on client creation to pass in the generated readings from MockReadings
    public ClientMeter(string clientId, List<MeterReading> initialReading)
    {
        this.clientId = clientId;
        readingsList = initialReading;
        latestReading = readingsList.Last();
    }

    public MeterReading GetLatestReading()
    {
        return latestReading;
    }

    public (MeterReading previous, MeterReading latest) GetLatestTwoReadings()
    {
        var previous = readingsList[readingsList.Count - 2];
        var latest = readingsList[readingsList.Count - 1];
        return (previous, latest);
        // AL NOTE - Need to consider error handling (if there's no previous readings etc)
    }
    
    public decimal GetLatestUsage()
    {
        var readings = GetLatestTwoReadings();
        return readings.latest.Kwh - readings.previous.Kwh;
    }

    // Assumes reading is a running total - QUESTION: are readings going to be sent as running totals or as the difference between latest two readings?
    public void AddReading(MeterReading reading)
    {
        latestReading = reading;
        readingsList.Add(reading);
    }

    public string GetClientId()
    {
        return clientId;
    }

    public void SetClientId(string clientId)
    {
        this.clientId = clientId;
    }
}