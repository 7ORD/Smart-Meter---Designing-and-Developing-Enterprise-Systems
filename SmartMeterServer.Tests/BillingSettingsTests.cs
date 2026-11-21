using NUnit.Framework;
using SmartMeterServer.Billing;


namespace SmartMeterServer.Tests;

public class BillingSettingsTests{

    [Test]
    public async Task TESTBillSet0001_Unit_Rate_Successfully_Retrieved()
    {
        // Arrange
        
        // Creates the Billing Settings Object
        var testBillingSettings = new BillingSettings();
        

        // Act

        //Retrieves the values from the API
        await testBillingSettings.InitSettings();

        // Assert - This checks that the Retrieved Unit Rate is present (not equal to 0).

        Console.WriteLine("The Retreieved Unit Rate Value is: " + testBillingSettings.UnitRate);

        Assert.That(testBillingSettings.UnitRate != 0);
    }

    [Test]
    public async Task TESTBillSet0002_Standing_Charge_Successfully_Retrieved()
    {
        // Arrange
        
        // Creates the Billing Settings Object
        var testBillingSettings = new BillingSettings();
        

        // Act

        //Retrieves the values from the API
        await testBillingSettings.InitSettings();

        // Assert - This checks that the Retrieved Standing Charge is present (not equal to 0).

        Console.WriteLine("The Retreieved Standing Charge Value is: " + testBillingSettings.StandingCharge);

        Assert.That(testBillingSettings.StandingCharge != 0);
    }
}