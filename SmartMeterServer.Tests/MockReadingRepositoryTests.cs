using NUnit.Framework;
using SmartMeterServer.Data;
using SmartMeterServer.Messages;


namespace SmartMeterServer.Tests;

public class MockReadingRepositoryTests{

    [Test]
    [Description("Checks that 20 Mock Readings are Successfully Generated")]
    public void TESTMRea0001_20_Mock_Readings_Are_Returned()

    {
        // Arrange
        
        IReadingRepository testMockReadingRepository = new MockReadingRepository();

        // Act

        List<MeterReading> mockReadingsList = testMockReadingRepository.GetAll();

        foreach(var value in mockReadingsList)
        {
            Console.WriteLine("Reading " + value.ReadingId + " has the following details - Timestamp: " + value.Timestamp + ", Kwh: " + value.Kwh);
        }

        // Assert - This checks that 20 mock readings have been returned.

        Assert.That(mockReadingsList.Count == 20);

    }

    [Test]
    [Description("Checks that 20 Mock Readings are Successfully Generated for a specific client")]
    public void TESTMRea0002_20_Mock_Readings_Related_To_A_Specific_Meter_Are_Returned([Values("meter1", "meter5", "meter100")] string meterID)

    {
        // Arrange
        
        IReadingRepository testMockReadingRepository = new MockReadingRepository();

        bool idEqualsParameter = true;

        // Act

        List<MeterReading> mockReadingsList = testMockReadingRepository.GetAllById(meterID);

        foreach(var value in mockReadingsList)
        {
            Console.WriteLine("Reading " + value.ReadingId + " has the following details - Timestamp: " + value.Timestamp + ", Kwh: " + value.Kwh);
            if (value.MeterId != meterID)
            {
                idEqualsParameter = false;
            }
        }

        // Assert - This checks that 20 mock readings have been returned, and that the ID matches the parameter ID.

        Assert.That(mockReadingsList.Count == 20 && idEqualsParameter == true);

    }

}