using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using SmartMeterServer.Data;
using SmartMeterServer.Messages;
using SmartMeterServer.Billing;

namespace SmartMeterServer.Registration;

public class RegistrationService(ConcurrentDictionary<string, ClientMeter> clientStore, IReadingRepository readingRepository)
{
     ConcurrentDictionary<string, ClientMeter> _clientStore = clientStore;
     IReadingRepository _readingRepository = readingRepository;

      public HistoryMessage? HandleRegistration(RegisterMessage registration)
    {
        string meterId = registration.MeterId;

        if (!clientAlreadyExists(meterId))
        {
            // What do we do if we received a reading without a registration?
    
            // If not, add it to store and generate readings - generating them here will mean each first time sending of a client will generate readings
            // meter ids should probably be hard coded in the client code
            Console.WriteLine($"New meter recorded: {meterId}");

            // Create Client with initial mock readings
            // TODO: Confirm the best way to handle mock readings. At the moment they are generated in response to a client sending a reading
            // TODO: Which in testing has shown to cause negative bill amounts
            ClientMeter newClient  = new(meterId, _readingRepository.GetAllById(meterId));
            Console.WriteLine(newClient.GetLatestReading());
            _clientStore[meterId] = newClient;
        }

        var historyMessage = new HistoryMessage(meterId, DateTimeOffset.Now, _clientStore[meterId].readingsList);

        return historyMessage;
    }
        private bool clientAlreadyExists(string meterId)
    {
        return _clientStore.ContainsKey(meterId);
    }
}

