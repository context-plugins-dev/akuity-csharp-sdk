namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetFeatureStatuses operation.
/// </summary>
public sealed record OrganizationServiceGetFeatureStatusesRequest
{
    public required string Id { get; init; }
}
