using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace SmartMeterServer.Messages;

public static class Topics {

    //server will subscribe to this and get readings from all the meters.
    public const string AllReadings = "meters/+/readings";

    //Topic publishes readings to, e.g. meters/meter-1/readings
    public static string Readings(string MeterId) => $"meters/{MeterId}/readings";

}