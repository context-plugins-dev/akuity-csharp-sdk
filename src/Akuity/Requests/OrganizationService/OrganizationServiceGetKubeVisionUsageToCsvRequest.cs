namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubeVisionUsageToCsv operation.
/// </summary>
public sealed record OrganizationServiceGetKubeVisionUsageToCsvRequest
{
    public required string OrganizationId { get; init; }
}
