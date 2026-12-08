using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceRotateInstanceAgentCredentials operation.
/// </summary>
public sealed record KargoServiceRotateInstanceAgentCredentialsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1RotateInstanceAgentCredentialsRequest Body { get; init; }
}
