namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListOrganizationApiKeys operation.
/// </summary>
public sealed record OrganizationServiceListOrganizationApiKeysRequest
{
    public required string Id { get; init; }
}
