using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceEnsureSsoConfiguration operation.
/// </summary>
public sealed record OrganizationServiceEnsureSsoConfigurationRequest
{
    public required string Id { get; init; }

    public required AkuityOrganizationV1EnsureSsoConfigurationRequest Body { get; init; }
}
