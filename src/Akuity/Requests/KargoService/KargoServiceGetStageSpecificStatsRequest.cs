using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetStageSpecificStats operation.
/// </summary>
public sealed record KargoServiceGetStageSpecificStatsRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityKargoV1GetStageSpecificStatsRequest Body { get; init; }
}
