using System.Net.Http.Json;
using Pcf.ReceivingFromPartner.Core.Abstractions;
using Pcf.ReceivingFromPartner.Core.Domain;

namespace Pcf.ReceivingFromPartner.Integration.GivingToCustomer;

public sealed class GivingToCustomerGateway(HttpClient httpClient) : IGivingToCustomerGateway
{
    public async Task CreatePromoCode(PromoCode promoCode, CancellationToken ct)
    {
        var request = new PromoCodeCreateRequest(
            promoCode.Id,
            promoCode.Code,
            promoCode.ServiceInfo,
            promoCode.BeginDate,
            promoCode.EndDate,
            promoCode.Partner.Id,
            promoCode.Preference.Id);

        using var response = await httpClient.PostAsJsonAsync("api/v1/promocodes", request, ct);
        response.EnsureSuccessStatusCode();
    }

    public sealed record PromoCodeCreateRequest(
        Guid Id,
        string Code,
        string ServiceInfo,
        DateTimeOffset BeginDate,
        DateTimeOffset EndDate,
        Guid PartnerId,
        Guid PreferenceId);
}