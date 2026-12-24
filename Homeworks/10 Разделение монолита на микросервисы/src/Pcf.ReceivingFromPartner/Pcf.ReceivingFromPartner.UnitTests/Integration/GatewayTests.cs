using System.Net;
using System.Text;
using System.Text.Json;
using AwesomeAssertions;
using Pcf.ReceivingFromPartner.Core.Domain;
using Pcf.ReceivingFromPartner.Integration.Administration;
using Pcf.ReceivingFromPartner.Integration.GivingToCustomer;

namespace Pcf.ReceivingFromPartner.UnitTests.Integration;

public class AdministrationGatewayTests
{
    [Fact]
    public async Task IsPartnerManager_WhenEmployeeIsNotFound_ReturnsFalse()
    {
        var employeeId = Guid.NewGuid();
        Uri? requestUri = null;
        using var httpClient = CreateHttpClient((request, _) =>
        {
            requestUri = request.RequestUri;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        });

        var result = await new AdministrationGateway(httpClient).IsPartnerManager(employeeId, CancellationToken.None);

        result.Should().BeFalse();
        requestUri!.AbsolutePath.Should().Be($"/api/v1/employees/{employeeId}");
    }

    [Fact]
    public async Task IsPartnerManager_WhenEmployeeHasPartnerManagerRole_ReturnsTrue()
    {
        using var httpClient = CreateHttpClient((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"role\":{\"name\":\"PartnerManager\"}}", Encoding.UTF8, "application/json")
        }));

        var result = await new AdministrationGateway(httpClient).IsPartnerManager(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task IsPartnerManager_WhenEmployeeHasDifferentRole_ReturnsFalse()
    {
        using var httpClient = CreateHttpClient((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"role\":{\"name\":\"Administrator\"}}", Encoding.UTF8, "application/json")
        }));

        var result = await new AdministrationGateway(httpClient).IsPartnerManager(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task IsPartnerManager_WhenAdministrationReturnsError_Throws()
    {
        using var httpClient = CreateHttpClient((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)));

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            new AdministrationGateway(httpClient).IsPartnerManager(Guid.NewGuid(), CancellationToken.None));
    }

    private static HttpClient CreateHttpClient(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
    {
        return new HttpClient(new StubHttpMessageHandler(handler))
        {
            BaseAddress = new Uri("http://administration.test/")
        };
    }
}

public class GivingToCustomerGatewayTests
{
    [Fact]
    public async Task CreatePromoCode_PostsPromoCodeContract()
    {
        var promoCode = CreatePromoCode();
        string? requestBody = null;
        Uri? requestUri = null;
        using var httpClient = new HttpClient(new StubHttpMessageHandler(async (request, ct) =>
        {
            requestUri = request.RequestUri;
            requestBody = await request.Content!.ReadAsStringAsync(ct);
            return new HttpResponseMessage(HttpStatusCode.Created);
        }))
        {
            BaseAddress = new Uri("http://giving-to-customer.test/")
        };

        await new GivingToCustomerGateway(httpClient).CreatePromoCode(promoCode, CancellationToken.None);

        requestUri!.AbsolutePath.Should().Be("/api/v1/promocodes");
        using var requestJson = JsonDocument.Parse(requestBody!);
        var root = requestJson.RootElement;
        root.GetProperty("id").GetGuid().Should().Be(promoCode.Id);
        root.GetProperty("code").GetString().Should().Be(promoCode.Code);
        root.GetProperty("serviceInfo").GetString().Should().Be(promoCode.ServiceInfo);
        root.GetProperty("beginDate").GetDateTimeOffset().Should().Be(promoCode.BeginDate);
        root.GetProperty("endDate").GetDateTimeOffset().Should().Be(promoCode.EndDate);
        root.GetProperty("partnerId").GetGuid().Should().Be(promoCode.Partner.Id);
        root.GetProperty("preferenceId").GetGuid().Should().Be(promoCode.Preference.Id);
    }

    [Fact]
    public async Task CreatePromoCode_WhenGivingToCustomerReturnsError_Throws()
    {
        using var httpClient = new HttpClient(new StubHttpMessageHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError))))
        {
            BaseAddress = new Uri("http://giving-to-customer.test/")
        };

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            new GivingToCustomerGateway(httpClient).CreatePromoCode(CreatePromoCode(), CancellationToken.None));
    }

    private static PromoCode CreatePromoCode()
    {
        var partnerId = Guid.NewGuid();
        var preferenceId = Guid.NewGuid();
        return new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "PROMO-TEST",
            ServiceInfo = "Service details",
            BeginDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
            EndDate = new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero),
            Partner = new Partner
            {
                Id = partnerId,
                Name = "Partner",
                IsActive = true,
                ManagerId = Guid.NewGuid()
            },
            Preference = new Preference
            {
                Id = preferenceId,
                Name = "Preference"
            }
        };
    }
}

internal sealed class StubHttpMessageHandler(
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return sendAsync(request, cancellationToken);
    }
}