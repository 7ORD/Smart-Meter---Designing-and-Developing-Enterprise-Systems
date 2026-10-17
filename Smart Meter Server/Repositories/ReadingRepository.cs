using MQTTnet;

namespace Smart_Meter_Server

{
    public class ReadingRepository
    {
        private readonly List<MeterReading> _readings = new();

        public void Add(MeterReading reading)
        {
            _readings.Add(reading);
        }

        public List<MeterReading> GetAll()
        {
            return _readings;
        }
    }
}