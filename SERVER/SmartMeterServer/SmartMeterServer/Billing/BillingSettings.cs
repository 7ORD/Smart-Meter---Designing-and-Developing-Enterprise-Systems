using System.Net.Http.Json;
using System.Reflection;
using Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments;

namespace SmartMeterServer.Billing;

public class BillingSettings()
{
    // Values from a public API: https://www.ukenergydata.co.uk/developers
    // Microsoft Docs for GET requests: https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient
    public decimal UnitRate;
    public decimal StandingCharge;
    public decimal BillingPeriod = 30;

    private record ApiResponse(DataWrapper data);
    private record DataWrapper(Current current);

    private record Current(
        string? quarter = null,
        decimal? annualBill = null,
        decimal? elecUnit = null,
        decimal? elecStanding = null,
        decimal? gasUnit = null
        );


    public async Task InitSettings()
    {
    HttpClient httpClient = new HttpClient();
    var uri = "https://www.ukenergydata.co.uk/data/v1/price-cap.json";
    var response = await httpClient.GetFromJsonAsync<ApiResponse>(uri);
    // Get the values from json
    UnitRate = response?.data.current.elecUnit ?? throw new InvalidOperationException("elecUnit is missing from JSON body");
    StandingCharge = response?.data.current.elecStanding ?? throw new InvalidOperationException("elecStanding is missing from JSON body");
    }    
}

