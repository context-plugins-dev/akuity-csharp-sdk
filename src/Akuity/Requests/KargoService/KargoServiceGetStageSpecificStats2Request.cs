using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetStageSpecificStats2 operation.
/// </summary>
public sealed record KargoServiceGetStageSpecificStats2Request
{
    public required string OrganizationId { get; init; }

    public required AkuityKargoV1GetStageSpecificStatsRequest Body { get; init; }
}
