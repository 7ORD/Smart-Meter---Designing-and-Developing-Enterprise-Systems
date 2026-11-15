using System;
using System.Collections.Generic;
using System.Text;
namespace SmartMeterServer.Mqtt;

public class MqttSettings
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1883;
    public string ClientId { get; set; } = "smartmeter-server";

    //Broker login. 
    public string? Username { get; set; }
    public string? Password { get; set; }
}