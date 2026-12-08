using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceUpdateKargoInstancesQuota operation.
/// </summary>
public sealed record OrganizationServiceUpdateKargoInstancesQuotaRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityOrganizationV1UpdateKargoInstancesQuotaRequest Body { get; init; }
}
