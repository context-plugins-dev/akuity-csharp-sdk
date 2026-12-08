using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetPromotionStats2 operation.
/// </summary>
public sealed record KargoServiceGetPromotionStats2Request
{
    public required string OrganizationId { get; init; }

    public required AkuityKargoV1GetPromotionStatsRequest Body { get; init; }
}
