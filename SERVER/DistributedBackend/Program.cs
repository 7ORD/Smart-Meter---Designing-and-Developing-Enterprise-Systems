// AL note to self - ConcurrentDictionary to hold a client ID and a list of their readings
// AL - Need to create a list of readings for each new client connection that comes in to serve as the bank of readings

// This is mainly just functions, the project was created as a console app
// This should probably be moved into the backend code once that exists
class Program
{
    static void Main()
    {
        MockReadings mockReadings = new MockReadings();
        List<Reading> mocks = mockReadings.GenerateMockReadings();
        mocks.ForEach(Console.WriteLine);
    }
}

