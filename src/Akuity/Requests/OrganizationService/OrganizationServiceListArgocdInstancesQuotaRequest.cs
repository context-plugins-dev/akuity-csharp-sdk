namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListArgocdInstancesQuota operation.
/// </summary>
public sealed record OrganizationServiceListArgocdInstancesQuotaRequest
{
    public required string OrganizationId { get; init; }
}
