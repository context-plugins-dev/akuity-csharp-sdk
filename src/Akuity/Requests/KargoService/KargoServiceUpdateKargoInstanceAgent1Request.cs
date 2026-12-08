using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceUpdateKargoInstanceAgent1 operation.
/// </summary>
public sealed record KargoServiceUpdateKargoInstanceAgent1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityKargoV1UpdateKargoInstanceAgentRequest Body { get; init; }
}
