using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pcf.ReceivingFromPartner.Core.Abstractions;
using Pcf.ReceivingFromPartner.Integration.Administration;
using Pcf.ReceivingFromPartner.Integration.GivingToCustomer;

namespace Pcf.ReceivingFromPartner.Integration;

public static class DependencyInjection
{
    public static IServiceCollection AddIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        var administrationApiUrl = GetRequiredBaseAddress(configuration, "IntegrationSettings:AdministrationApiUrl");
        var givingToCustomerApiUrl = GetRequiredBaseAddress(configuration, "IntegrationSettings:GivingToCustomerApiUrl");

        services.AddHttpClient<IAdministrationGateway, AdministrationGateway>(client =>
            client.BaseAddress = administrationApiUrl);

        services.AddHttpClient<IGivingToCustomerGateway, GivingToCustomerGateway>(client =>
            client.BaseAddress = givingToCustomerApiUrl);

        return services;
    }

    private static Uri GetRequiredBaseAddress(IConfiguration configuration, string settingName)
    {
        var value = configuration[settingName];
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Configuration value '{settingName}' must be set.");

        if (!Uri.TryCreate(value, UriKind.Absolute, out var address) ||
            (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException($"Configuration value '{settingName}' must be a valid absolute HTTP or HTTPS URL.");
        }

        return address;
    }
}
