namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceRejectOrganization operation.
/// </summary>
public sealed record OrganizationServiceRejectOrganizationRequest
{
    public required string Id { get; init; }
}
