using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceUpdateInstanceAgentVersion1 operation.
/// </summary>
public sealed record KargoServiceUpdateInstanceAgentVersion1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1UpdateInstanceAgentVersionRequest Body { get; init; }
}
