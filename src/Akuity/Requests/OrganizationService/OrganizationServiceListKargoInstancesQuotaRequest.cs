namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKargoInstancesQuota operation.
/// </summary>
public sealed record OrganizationServiceListKargoInstancesQuotaRequest
{
    public required string OrganizationId { get; init; }
}
