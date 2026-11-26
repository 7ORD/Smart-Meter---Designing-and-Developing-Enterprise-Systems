using System.Threading.Channels;
using SmartMeterServer.Registration;
using SmartMeterServer.Messages;
using SmartMeterServer.Mqtt;
using MQTTnet;
using MQTTnet.Protocol;
using System.Data;

namespace SmartMeterServer.Processors;

public class RegistrationProcessor(Channel<RegisterMessage> registrations, RegistrationService registrationService, MqttPublisher publisher)
{

     public async Task StartAsync(CancellationToken ct)
    {
        // Loop that handles the logic for registrations in the registration channel
        // It is a Task, so that it runs alongside the registration channel
        await foreach (var registration in registrations.Reader.ReadAllAsync(ct))
        {
            try
            {
                var historyMessage = registrationService.HandleRegistration(registration); 
                if (historyMessage is null) // Incase there was an issue with handling the registration or a duplicate registration has been processed
                {
                    Console.WriteLine("[ERROR] History message null");
                    continue;
                }
                var historyMessageJson = MessageJson.Serialize<HistoryMessage>(historyMessage);

                // Publish bill messages to the 'meters/{meterId}/bill topic
                // Use the ApplicationMessageBuilder so the message can have the RetainFlag
                // docs: https://github.com/dotnet/MQTTnet/wiki/Client#publishing-messages
                var message = new MqttApplicationMessageBuilder()
                .WithTopic(Topics.History(historyMessage.MeterId))
                .WithPayload(historyMessageJson)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .WithRetainFlag()
                .Build();

                await publisher.PublishAsync(message, ct);
            }

            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error handling registration: {ex}");
            }
        }
    }
}