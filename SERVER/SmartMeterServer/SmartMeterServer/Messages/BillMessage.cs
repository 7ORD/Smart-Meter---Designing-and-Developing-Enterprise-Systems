namespace SmartMeterServer.Messages;

// The bill message that is published to a mosquitto topic
public record BillMessage(Guid BillId, string MeterId, DateTimeOffset Timestamp, decimal PriceToPay);