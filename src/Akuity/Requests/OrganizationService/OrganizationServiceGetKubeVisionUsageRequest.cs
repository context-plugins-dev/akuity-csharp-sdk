namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubeVisionUsage operation.
/// </summary>
public sealed record OrganizationServiceGetKubeVisionUsageRequest
{
    public required string OrganizationId { get; init; }
}
