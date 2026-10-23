namespace SmartMeterServer.Messages;

/*
 ReadingId used so the server has a way of checking if it has already arrived once.
MeterID is the unique ID of the meter
Timestamp is for when the reading was taken
  
  
 */



public record MeterReading(
    Guid ReadingId,
    string MeterId,
    DateTimeOffset Timestamp,
    decimal Kwh
    );