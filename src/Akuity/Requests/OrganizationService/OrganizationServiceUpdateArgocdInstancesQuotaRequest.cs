using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateArgocdInstancesQuota operation.
/// </summary>
public sealed record OrganizationServiceUpdateArgocdInstancesQuotaRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1UpdateArgocdInstancesQuotaRequest Body { get; init; }
}
