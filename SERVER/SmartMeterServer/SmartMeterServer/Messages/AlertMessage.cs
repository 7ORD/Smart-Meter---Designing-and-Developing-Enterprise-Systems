namespace SmartMeterServer.Messages;

// The alert message that is published to a mosquitto topic
public record AlertMessage(DateTimeOffset Timestamp, string AlertContent);