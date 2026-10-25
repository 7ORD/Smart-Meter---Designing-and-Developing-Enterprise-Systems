using SmartMeterServer.Messages;

namespace SmartMeterServer.Data;

public interface IReadingRepository
{
    // Will this have to be concurrent or is an normal list ok?

    public List<MeterReading> GetAll();

    public List<MeterReading> GetAllById(string meterId);
}