class Reading
{
    // timestamp, and value
    private System.DateTime timeStamp;
    public double reading;

    public Reading(DateTime t, double r)
    {
        timeStamp = t;
        reading = r;
    }

    public override string ToString()
    {
        return $"{timeStamp}: Reading {reading.ToString("F3")}";
    }
}