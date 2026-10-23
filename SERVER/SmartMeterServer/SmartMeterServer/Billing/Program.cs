// AL note to self - ConcurrentDictionary to hold a client ID and a list of their readings
// AL - Need to create a list of readings for each new client connection that comes in to serve as the bank of readings

// This is mainly just functions, the project was created as a console app
// This should probably be moved into the backend code once that exists
using System.Collections.Concurrent;

// class Program
// {
//     static void Main()
//     {
//         // Create 5 ClientMeters with mock data
//         // And store them
//         ConcurrentDictionary<string, ClientMeter> ClientStore = new();

//         for (int i = 0; i < 5; i++)
//         {
//             ClientMeter newClientMeter = new ClientMeter($"{i}", MockReadings.GenerateMockReadings());
//             ClientStore[$"{i}"] = newClientMeter;
//         }

//         foreach (var meter in ClientStore.Values)
//         {
//             Console.WriteLine($"Client id: {meter.GetClientId()} - {meter.GetLatestReading()} - usage {meter.GetLatestUsage():F3} kWh");
//         }
//     }
// }

