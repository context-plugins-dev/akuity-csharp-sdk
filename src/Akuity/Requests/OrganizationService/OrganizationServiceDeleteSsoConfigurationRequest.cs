namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteSsoConfiguration operation.
/// </summary>
public sealed record OrganizationServiceDeleteSsoConfigurationRequest
{
    public required string Id { get; init; }
}
