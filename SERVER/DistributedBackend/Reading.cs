class Reading
{
    // AL NOTE to self - start all readings at 0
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
        return $"{timeStamp}: Reading {reading.ToString("00000.000")}";
    }
}