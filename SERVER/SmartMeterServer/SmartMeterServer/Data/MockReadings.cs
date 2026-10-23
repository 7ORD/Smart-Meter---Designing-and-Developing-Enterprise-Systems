using System.ComponentModel.DataAnnotations;
using static System.Random;
using SmartMeterServer.Messages;

static class MockReadings
{
    public static List<MeterReading> GenerateMockReadings()
    {
        // Will generate 20 readings and add them to the list
        List<MeterReading> mockReadingsList = [];
        Random fixedRand = new();
        var monthInt = 20;

        for (int i = 0; i < 20; i++)
        {
            // Generate new reading (trying to make number look realistic)
            var random = new decimal(fixedRand.NextDouble()*1000);
            var timeStamp = DateTime.Today;
            timeStamp = timeStamp.AddMonths(-monthInt);
            monthInt--;

            if (i == 0)
            {
                var newReading = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "meter0",
                    Timestamp = timeStamp,
                    Kwh = random
                };
                 mockReadingsList.Add(newReading);
            } else
            {
                // Adding new reading to previous months reading
                var newReading = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "meter0",
                    Timestamp = timeStamp,
                    Kwh =  mockReadingsList[i-1].Kwh + random
                };
                mockReadingsList.Add(newReading);
            } 

        }
        
        return mockReadingsList;
    }
}