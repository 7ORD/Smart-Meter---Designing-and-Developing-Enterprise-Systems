using System.ComponentModel.DataAnnotations;
using static System.Random;
using SmartMeterServer.Messages;
using SmartMeterServer.Data;

// Mocks a persistent database by generating some initial meter readings for a client
public class MockReadingRepository : IReadingRepository
{
    // TEST: Returns 20 MeterReadings with real values
    public List<MeterReading> GetAll()
    {
        // Will generate 20 readings and add them to the list
        List<MeterReading> mockReadingsList = [];
        Random fixedRand = new();
        var monthInt = 20;
        var max = 280;
        var min = 190;


        for (int i = 0; i < 20; i++)
        {
            // Generate new reading (trying to make number look realistic)
            var random = new decimal(fixedRand.NextDouble() * (max - min) + min);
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
                // Adding new reading to previous days reading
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

    // TEST: Returns 20 MeterReadings with real values and that MeterID matches given parameter
    public List<MeterReading> GetAllById(string meterId)
    {
        // Will generate 20 readings and add them to the list
        List<MeterReading> mockReadingsList = [];
        Random fixedRand = new();
        var monthInt = 20;
        var max = 280;
        var min = 190;

        for (int i = 0; i < 20; i++)
        {
            // Generate new reading (trying to make number look realistic)
            var random = new decimal(fixedRand.NextDouble() * (max - min) + min);
            var timeStamp = DateTime.Today;
            timeStamp = timeStamp.AddMonths(-monthInt);
            monthInt--;

            if (i == 0)
            {
                var newReading = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = meterId,
                    Timestamp = timeStamp,
                    Kwh = random
                };
                 mockReadingsList.Add(newReading);
            } else
            {
                // Adding new reading to previous months reading
                var newReading = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = meterId,
                    Timestamp = timeStamp,
                    Kwh =  mockReadingsList[i-1].Kwh + random
                };
                mockReadingsList.Add(newReading);
            } 

        }
        
        return mockReadingsList;
    }
}