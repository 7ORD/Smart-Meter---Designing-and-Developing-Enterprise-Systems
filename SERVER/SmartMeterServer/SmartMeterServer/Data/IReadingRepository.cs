using SmartMeterServer.Messages;

namespace SmartMeterServer.Data;

public interface IReadingRepository
{
    public List<MeterReading> GetAll();

    public List<MeterReading> GetAllById(string meterId);
}