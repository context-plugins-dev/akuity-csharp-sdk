using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetStageSpecificStats1 operation.
/// </summary>
public sealed record KargoServiceGetStageSpecificStats1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required AkuityKargoV1GetStageSpecificStatsRequest Body { get; init; }
}
