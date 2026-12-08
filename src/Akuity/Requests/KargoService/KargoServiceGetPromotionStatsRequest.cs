using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetPromotionStats operation.
/// </summary>
public sealed record KargoServiceGetPromotionStatsRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityKargoV1GetPromotionStatsRequest Body { get; init; }
}
