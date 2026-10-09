using System.ComponentModel.DataAnnotations;
using static System.Random;

static class MockReadings
{
    public static List<Reading> GenerateMockReadings()
    {
        // Will generate 20 readings and add them to the list
        List<Reading> mockReadingsList = [];
        Random fixedRand = new();
        var monthInt = 20;

        for (int i = 0; i < 20; i++)
        {
            // Generate new reading (trying to make number look realistic)
            var random = fixedRand.NextDouble()*1000;
            var timeStamp = DateTime.Today;
            timeStamp = timeStamp.AddMonths(-monthInt);
            monthInt--;

            if (i == 0)
            {
                var newReading = new Reading(timeStamp, random);
                 mockReadingsList.Add(newReading);
            } else
            {
                // Adding new reading to previous months reading
                var newReading = new Reading(timeStamp, mockReadingsList[i-1].reading + random);
                mockReadingsList.Add(newReading);
            } 

        }
        
        return mockReadingsList;
    }
}