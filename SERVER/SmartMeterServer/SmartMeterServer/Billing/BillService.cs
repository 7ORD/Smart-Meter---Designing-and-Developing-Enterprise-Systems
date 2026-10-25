using SmartMeterServer.Messages;

namespace SmartMeterServer.Billing;

public static class BillService
{
    
    public static void HandleReading(MeterReading meterReading)
    {
        Console.WriteLine(meterReading);
    }
}