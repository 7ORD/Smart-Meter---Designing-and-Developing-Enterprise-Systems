using MQTTnet;

namespace Smart_Meter_Server

{
    public class MeterReading
    {
        public string MeterId { get; set; } = string.Empty;
        public double Reading { get; set; }
        public DateTime Timestamp { get; set; }
    }
}