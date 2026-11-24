using NUnit.Framework;
using SmartMeterServer.Billing;
using SmartMeterServer.Data;
using System.Collections.Concurrent;
using SmartMeterServer.Messages;



namespace SmartMeterServer.Tests;

public class BillingServicesTests{

    [Test]
    [Description("When a new reading comes in, if that reading has already been accounted for, then it should be ignored (incase the same reading is sent twice by mistake).")]
    public void TESTBillSer0001_Readings_With_Matching_GUID_Cannot_Be_Processed_Twice()

    
    {
        // Arrange
        
        // Creates new DateTime Timestamps for the test readings

        var testDateTime1 = new DateTimeOffset(2026, 11, 18, 00, 00, 00, TimeSpan.FromHours(0));
        var testDateTime2 = new DateTimeOffset(2026, 11, 19, 00, 00, 00, TimeSpan.FromHours(0));

        // Creates a list of test readings
        List<MeterReading> testReadingsList = new List<MeterReading>();

        
        // Creates Custom GUID's (Allows control of two GUID's matching)

        var testGUID1 = new Guid("00000000-0000-4000-8000-000000000001");

        // Creates Test Reading and adds it to the readings list.

        var testReading1 = new MeterReading{
                    ReadingId = testGUID1,
                    MeterId = "testClient1",
                    Timestamp = testDateTime1,
                    Kwh = 10600m
                };
        testReadingsList.Add(testReading1);

        // Creates Test Reading ready to be added as a newly recieved reading.
        var testReading2 = new MeterReading{
                    ReadingId = testGUID1,
                    MeterId = "testClient1",
                    Timestamp = testDateTime2,
                    Kwh = 10700m
                };
        

        // Creates a test client, along with it's readings assigned to it.

        var testClient1 = new ClientMeter("testClient1", testReadingsList);


        // Create the clientStore, billService and MockReadingRepository
        var testClientStore = new ConcurrentDictionary<string, ClientMeter>();
        IReadingRepository testMockReadingRepository = new MockReadingRepository();


        // Adds the created client to the dictionary testClientStore
        testClientStore.TryAdd("testClient1", testClient1);


        // Creates the pricing values (data mocked)
        var testBillingSettings = new BillingSettings();
        
        testBillingSettings.UnitRate = 25m;
        testBillingSettings.StandingCharge = 50m;


        // Creates the Bill Service Object
        var testBillService = new BillService(testClientStore, testMockReadingRepository, testBillingSettings);

        // Act - This handles the readings with the same GUID's

        var billingMessage1 = testBillService.HandleReading(testReading1);

        testReadingsList.Add(testReading2);

        var billingMessage2 = testBillService.HandleReading(testReading2);
        
        Console.WriteLine("Reading 1 Billing Message: " + billingMessage1);

        // Assert - This checks that the second reading is not created, since there is already a reading with the same GUID.

        Assert.That(billingMessage1 != null && billingMessage2 == null);

    }

    [Test]
    [Description("If a reading is received that is older than the latest record timestamp, then it should not be processed.")]
    public void TESTBillSer0002_Readings_With_Timestamps_Older_Than_Latest_Reading_Cannot_Be_Processed([Values(2026, 2024)] int testReading2Year, [Values(11, 3)] int testReading2Month, [Values(18, 5)] int testReading2Day)

    {
        // Arrange
        
        // Creates new DateTime Timestamps for the test readings

        var testDateTime1 = new DateTimeOffset(2026, 12, 19, 00, 00, 00, TimeSpan.FromHours(0));
        var testDateTime2 = new DateTimeOffset(testReading2Year, testReading2Month, testReading2Day, 00, 00, 00, TimeSpan.FromHours(0));

        // Creates a list of test readings
        List<MeterReading> testReadingsList = new List<MeterReading>();


        // Creates Test Reading and adds it to the readings list. Reading 2 has a timestamp that is older than Reading 1.

        var testReading1 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime1,
                    Kwh = 10600m
                };
        testReadingsList.Add(testReading1);

        // Creates Test Reading ready to be added as a newly received reading.
        var testReading2 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime2,
                    Kwh = 10700m
                };
        

        // Creates a test client, along with it's readings assigned to it.

        var testClient1 = new ClientMeter("testClient1", testReadingsList);


        // Create the clientStore, billService and MockReadingRepository
        var testClientStore = new ConcurrentDictionary<string, ClientMeter>();
        IReadingRepository testMockReadingRepository = new MockReadingRepository();


        // Adds the created client to the dictionary testClientStore
        testClientStore.TryAdd("testClient1", testClient1);


        // Creates the pricing values (data mocked)
        var testBillingSettings = new BillingSettings();
        
        testBillingSettings.UnitRate = 25m;
        testBillingSettings.StandingCharge = 50m;


        // Creates the Bill Service Object
        var testBillService = new BillService(testClientStore, testMockReadingRepository, testBillingSettings);

        // Act - This handles the two readings

        var billingMessage1 = testBillService.HandleReading(testReading1);

        testReadingsList.Add(testReading2);

        var billingMessage2 = testBillService.HandleReading(testReading2);
        

        // Assert - This checks that the second reading is not created, since the timestamp is older than the previous reading.

        Assert.That(billingMessage1 != null && billingMessage2 == null);

    }

    [Test]
    [Description("If a reading is received that has a lower KwH reading than the latest reading, then it should not be processed.")]
    public void TESTBillSer0003_Readings_With_Lower_KwH_Reading_Than_Latest_Reading_Cannot_Be_Processed([Values(10700, 10000.05, 1)] decimal testReading2KwH)

    {
        // Arrange
        
        // Creates new DateTime Timestamps for the test readings

        var testDateTime1 = new DateTimeOffset(2026, 11, 18, 00, 00, 00, TimeSpan.FromHours(0));
        var testDateTime2 = new DateTimeOffset(2026, 11, 19, 00, 00, 00, TimeSpan.FromHours(0));

        // Creates a list of test readings
        List<MeterReading> testReadingsList = new List<MeterReading>();


        // Creates Test Reading and adds it to the readings list. Reading 2 has a KwH Reading that is lower than Reading 1.

        var testReading1 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime1,
                    Kwh = 10800m
                };
        testReadingsList.Add(testReading1);

        // Creates Test Reading ready to be added as a newly received reading.
        var testReading2 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime2,
                    Kwh = testReading2KwH
                };
        

        // Creates a test client, along with it's readings assigned to it.

        var testClient1 = new ClientMeter("testClient1", testReadingsList);


        // Create the clientStore, billService and MockReadingRepository
        var testClientStore = new ConcurrentDictionary<string, ClientMeter>();
        IReadingRepository testMockReadingRepository = new MockReadingRepository();


        // Adds the created client to the dictionary testClientStore
        testClientStore.TryAdd("testClient1", testClient1);


        // Creates the pricing values (data mocked)
        var testBillingSettings = new BillingSettings();
        
        testBillingSettings.UnitRate = 25m;
        testBillingSettings.StandingCharge = 50m;


        // Creates the Bill Service Object
        var testBillService = new BillService(testClientStore, testMockReadingRepository, testBillingSettings);

        // Act - This handles the readings

        var billingMessage1 = testBillService.HandleReading(testReading1);

        testReadingsList.Add(testReading2);

        var billingMessage2 = testBillService.HandleReading(testReading2);
        

        // Assert - This checks that the second reading is not created, since the KwH reading is less than the latest reading

        Assert.That(billingMessage1 != null && billingMessage2 == null);

    }

    [Test]
    [Description("When a valid reading is taken, a bill message is returned, with information about the billing/billing amount.")]
    public void TESTBillSer0004_Valid_Readings_Are_Processed_And_Bill_Message_Is_Returned([Values(10900, 11591.82, 20000)] decimal testReading2KwH, [Values(19, 23)] int testReading2Day)

    {
        // Arrange
        
        // Creates new DateTime Timestamps for the test readings

        var testDateTime1 = new DateTimeOffset(2026, 11, 18, 00, 00, 00, TimeSpan.FromHours(0));
        var testDateTime2 = new DateTimeOffset(2026, 11, testReading2Day, 00, 00, 00, TimeSpan.FromHours(0));

        // Creates a list of test readings
        List<MeterReading> testReadingsList = new List<MeterReading>();


        // Creates Test Reading and adds it to the readings list.

        var testReading1 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime1,
                    Kwh = 10800m
                };
        testReadingsList.Add(testReading1);

        // Creates Test Reading ready to be added as a newly received reading.
        var testReading2 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime2,
                    Kwh = testReading2KwH
                };
        

        // Creates a test client, along with it's readings assigned to it.

        var testClient1 = new ClientMeter("testClient1", testReadingsList);


        // Create the clientStore, billService and MockReadingRepository
        var testClientStore = new ConcurrentDictionary<string, ClientMeter>();
        IReadingRepository testMockReadingRepository = new MockReadingRepository();


        // Adds the created client to the dictionary testClientStore
        testClientStore.TryAdd("testClient1", testClient1);


        // Creates the pricing values (data mocked)
        var testBillingSettings = new BillingSettings();
        
        testBillingSettings.UnitRate = 25m;
        testBillingSettings.StandingCharge = 50m;


        // Creates the Bill Service Object
        var testBillService = new BillService(testClientStore, testMockReadingRepository, testBillingSettings);

        // Act

        var billingMessage1 = testBillService.HandleReading(testReading1);

        testReadingsList.Add(testReading2);

        var billingMessage2 = testBillService.HandleReading(testReading2);

        // Assert - This checks that both readings return a billing message.
        
        Console.WriteLine("Billing Message 1: " + billingMessage1);
        Console.WriteLine("Billing Message 2: " + billingMessage2);

        Assert.That(billingMessage1 != null && billingMessage2 != null);

    }

    [Test]
    [Description("When a valid reading is taken, a bill message is returned, with information about the billing/billing amount, for two seperate clients.")]
    public void TESTBillSer0005_Valid_Readings_Are_Processed_For_Two_Clients_And_Bill_Message_Is_Returned([Values(10900, 11591.82)] decimal testReading2KwHCl1, [Values(19, 23)] int testReading2DayCl1, [Values(10950, 13591.95)] decimal testReading2KwHCl2, [Values(19, 27)] int testReading2DayCl2)

    {
        // Arrange
        
        // Creates new DateTime Timestamps for the test readings

        var testDateTime1Cl1 = new DateTimeOffset(2026, 11, 18, 00, 00, 00, TimeSpan.FromHours(0));
        var testDateTime2Cl1 = new DateTimeOffset(2026, 11, testReading2DayCl1, 00, 00, 00, TimeSpan.FromHours(0));

        var testDateTime1Cl2 = new DateTimeOffset(2026, 11, 18, 00, 00, 00, TimeSpan.FromHours(0));
        var testDateTime2Cl2 = new DateTimeOffset(2026, 11, testReading2DayCl2, 00, 00, 00, TimeSpan.FromHours(0));

        // Creates a list of test readings for Client1
        List<MeterReading> testReadingsListCl1 = new List<MeterReading>();

        // Creates a list of test readings for Client 2
        List<MeterReading> testReadingsListCl2 = new List<MeterReading>();


        // Creates Test Reading and adds it to the readings list for client 1.

        var testReading1Cl1 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime1Cl1,
                    Kwh = 10800m
                };
        testReadingsListCl1.Add(testReading1Cl1);

        // Creates Test Reading ready to be added as a newly received reading.
        var testReading2Cl1 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient1",
                    Timestamp = testDateTime2Cl1,
                    Kwh = testReading2KwHCl1
                };

        // Creates Test Reading and adds it to the readings list for client 2.

        var testReading1Cl2 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient2",
                    Timestamp = testDateTime1Cl2,
                    Kwh = 10800m
                };
        testReadingsListCl2.Add(testReading1Cl2);

        // Creates Test Reading ready to be added as a newly received reading.
        var testReading2Cl2 = new MeterReading{
                    ReadingId = Guid.NewGuid(),
                    MeterId = "testClient2",
                    Timestamp = testDateTime2Cl2,
                    Kwh = testReading2KwHCl2
                };
        

        // Creates a test client, along with it's readings assigned to it.

        var testClient1 = new ClientMeter("testClient1", testReadingsListCl1);

        // Creates another test client, along with it's readings assigned to it.

        var testClient2 = new ClientMeter("testClient2", testReadingsListCl2);


        // Create the clientStore, billService and MockReadingRepository
        var testClientStore = new ConcurrentDictionary<string, ClientMeter>();
        IReadingRepository testMockReadingRepository = new MockReadingRepository();


        // Adds the created client to the dictionary testClientStore
        testClientStore.TryAdd("testClient1", testClient1);
        testClientStore.TryAdd("testClient2", testClient2);


        // Creates the pricing values (data mocked)
        var testBillingSettings = new BillingSettings();
        
        testBillingSettings.UnitRate = 25m;
        testBillingSettings.StandingCharge = 50m;


        // Creates the Bill Service Object
        var testBillService = new BillService(testClientStore, testMockReadingRepository, testBillingSettings);

        // Act

        var billingMessage1Cl1 = testBillService.HandleReading(testReading1Cl1);


        var billingMessage1Cl2 = testBillService.HandleReading(testReading1Cl2);


        testReadingsListCl1.Add(testReading2Cl1);

        var billingMessage2Cl1 = testBillService.HandleReading(testReading2Cl1);

        testReadingsListCl2.Add(testReading2Cl2);

        var billingMessage2Cl2 = testBillService.HandleReading(testReading2Cl2);

        // Assert - This checks that both readings return a billing message.
        
        Console.WriteLine("Client 1 Billing Message 1: " + billingMessage1Cl1);
        Console.WriteLine("Client 1 Billing Message 2: " + billingMessage2Cl1);

        Console.WriteLine("Client 2 Billing Message 1: " + billingMessage1Cl2);
        Console.WriteLine("Client 2 Billing Message 2: " + billingMessage2Cl2);

        Assert.That(billingMessage1Cl1 != null && billingMessage2Cl1 != null  && billingMessage1Cl2 != null && billingMessage2Cl2 != null);

    }

}