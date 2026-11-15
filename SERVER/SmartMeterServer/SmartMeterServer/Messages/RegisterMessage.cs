namespace SmartMeterServer.Messages;

public record RegisterMessage(string MeterId, DateTimeOffset Timestamp);