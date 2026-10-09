class ClientMeter
{
    private string clientId; //readonly?
    List<Reading> readingsList;
    Reading latestReading;

    public ClientMeter(string clientId)
    {
        this.clientId = clientId;
    }
    
    // This constructor can be used on client creation to pass in the generated readings from MockReadings
    public ClientMeter(string clientId, List<Reading> initialReading)
    {
        this.clientId = clientId;
        readingsList = initialReading;
        latestReading = readingsList.Last();
    }

    public Reading GetLatestReading()
    {
        return latestReading;
    }

    // Assumes reading is a running total - QUESTION: are readings going to be sent as running totals or as the difference between latest two readings?
    public void AddReading(Reading reading)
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