using System.Net;
using System.Net.Http.Json;
using Pcf.ReceivingFromPartner.Core.Abstractions;

namespace Pcf.ReceivingFromPartner.Integration.Administration;

public sealed class AdministrationGateway(HttpClient httpClient) : IAdministrationGateway
{
    public async Task<bool> IsPartnerManager(Guid employeeId, CancellationToken ct)
    {
        using var response = await httpClient.GetAsync($"api/v1/employees/{employeeId}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return false;

        response.EnsureSuccessStatusCode();

        var employee = await response.Content.ReadFromJsonAsync<EmployeeResponse>(cancellationToken: ct);
        return string.Equals(employee?.Role?.Name, "PartnerManager", StringComparison.Ordinal);
    }

    public sealed record EmployeeResponse(RoleResponse? Role);

    public sealed record RoleResponse(string? Name);
}