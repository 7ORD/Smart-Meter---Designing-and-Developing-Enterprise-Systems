namespace SmartMeterServer.Messages;

// A history message is a list of all readings for a specific meter.
// The idea is the client can use this as a starting point for generating readings
// In theory, if the client disconnects and re-connects, on re-registration it will start from where it left off
public record HistoryMessage(string MeterId, DateTimeOffset Timestamp, List<MeterReading> History);