namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetSsoConfiguration operation.
/// </summary>
public sealed record OrganizationServiceGetSsoConfigurationRequest
{
    public required string Id { get; init; }
}
