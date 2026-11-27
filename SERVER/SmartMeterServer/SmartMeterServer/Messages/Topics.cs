using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace SmartMeterServer.Messages;

public static class Topics {

    //server will subscribe to this and get readings from all the meters.
    public const string AllReadings = "meters/+/readings";

    //server will subscribe to this and get registrations from all the meters.
    public const string AllRegistrations = "meters/+/register";

    //Topic publishes readings to, e.g. meters/meter-1/readings
    public static string Readings(string MeterId) => $"meters/{MeterId}/readings";

    // Topic to publish bills to, e.g. meters/meter-1/bill
    public static string Bill(string MeterId) => $"meters/{MeterId}/bill";

    // Topic to publish history to, e.g. meters/meter-1/history
    // Should only ever have 1 message in topic
    public static string History(string MeterId) => $"meters/{MeterId}/history";

    // Topic for publishing alerts to, e.g. meters/meter-1/alerts
    public static string Alerts(string MeterId) => $"meters/{MeterId}/alerts";
}