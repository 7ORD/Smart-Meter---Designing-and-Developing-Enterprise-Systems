using System;

namespace SmartMeterServer.Messages;

/*
 ReadingId used so the server has a way of checking if it has already arrived once.
MeterID is the unique ID of the meter
Timestamp is for when the reading was taken
  
  
 */


// https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
public record MeterReading {
    // Changing to "record class" so we can add methods to MeterRreading
    public Guid ReadingId { get; init; }
    public required string MeterId { get; init; }
    public required DateTimeOffset Timestamp { get; init; }
    public required decimal Kwh { get; init; }

    
public override string ToString()
    {
        return $"GUID: {ReadingId} | {Timestamp} Meter ID: {MeterId} Reading: {Kwh.ToString("F2")}";
    }
} 

