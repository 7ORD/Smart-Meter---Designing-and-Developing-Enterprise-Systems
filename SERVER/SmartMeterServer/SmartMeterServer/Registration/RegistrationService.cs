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

      public HistoryMessage HandleRegistration(RegisterMessage registration)
    {
        string meterId = registration.MeterId;

        // If it's the first time a client is registering, store it and generate the mock readings
        if (!clientAlreadyExists(meterId))
        {
            Console.WriteLine($"[INFO] New meter recorded: {meterId}");

            // Create Client with initial mock readings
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

