using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;

namespace SmartMeterServer.Messages;

//Converts messages to and from JSON


public static class MessageJson
{

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    //Serialize used for sending objects
    public static string Serialize <T>(T message) => JsonSerializer.Serialize(message, Options);

    //Deserialize used for receiving objects
    public static T? Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, Options);



}
