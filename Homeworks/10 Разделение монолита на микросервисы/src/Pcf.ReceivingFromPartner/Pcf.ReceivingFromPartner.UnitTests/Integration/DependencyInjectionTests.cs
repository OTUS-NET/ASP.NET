using AwesomeAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pcf.ReceivingFromPartner.Integration;

namespace Pcf.ReceivingFromPartner.UnitTests.Integration;

public class DependencyInjectionTests
{
    [Fact]
    public void AddIntegration_WhenAdministrationUrlIsMissing_Throws()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["IntegrationSettings:GivingToCustomerApiUrl"] = "http://giving-to-customer.test"
            })
            .Build();

        var exception = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddIntegration(configuration));

        exception.Message.Should().Contain("IntegrationSettings:AdministrationApiUrl");
    }

    [Fact]
    public void AddIntegration_WhenGivingToCustomerUrlIsMissing_Throws()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["IntegrationSettings:AdministrationApiUrl"] = "http://administration.test"
            })
            .Build();

        var exception = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddIntegration(configuration));

        exception.Message.Should().Contain("IntegrationSettings:GivingToCustomerApiUrl");
    }
}