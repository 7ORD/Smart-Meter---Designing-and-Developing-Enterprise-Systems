namespace SmartMeterServer.Messages;

// The registration message that is read by the server and used to store client details and generate mock readings
public record RegisterMessage(string MeterId, DateTimeOffset Timestamp);