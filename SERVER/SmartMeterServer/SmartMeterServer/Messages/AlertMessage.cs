
namespace SmartMeterServer.Messages;

public record AlertMessage(DateTimeOffset Timestamp, string AlertContent);