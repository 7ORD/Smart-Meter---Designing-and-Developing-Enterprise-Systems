class Reading
{
    // timestamp, and value
    private readonly System.DateTime timeStamp;
    public readonly double reading;

    public Reading(DateTime timeStamp, double reading)
    {
        this.timeStamp = timeStamp;
        this.reading = reading;
    }

    public override string ToString()
    {
        return $"{timeStamp}: Reading {reading.ToString("F3")}";
    }
}