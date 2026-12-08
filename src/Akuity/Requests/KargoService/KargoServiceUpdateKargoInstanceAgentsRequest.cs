using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceUpdateKargoInstanceAgents operation.
/// </summary>
public sealed record KargoServiceUpdateKargoInstanceAgentsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityKargoV1UpdateKargoInstanceAgentsRequest Body { get; init; }
}
