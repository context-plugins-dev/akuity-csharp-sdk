using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceUpdateInstanceAgentVersion operation.
/// </summary>
public sealed record KargoServiceUpdateInstanceAgentVersionRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1UpdateInstanceAgentVersionRequest Body { get; init; }
}
