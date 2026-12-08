using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceUpdateKargoInstanceAgents1 operation.
/// </summary>
public sealed record KargoServiceUpdateKargoInstanceAgents1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1UpdateKargoInstanceAgentsRequest Body { get; init; }
}
