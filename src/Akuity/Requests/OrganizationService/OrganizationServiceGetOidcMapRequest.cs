namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetOidcMap operation.
/// </summary>
public sealed record OrganizationServiceGetOidcMapRequest
{
    public required string Id { get; init; }
}
