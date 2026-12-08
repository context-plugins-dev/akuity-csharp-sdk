using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetPromotionEvents2 operation.
/// </summary>
public sealed record KargoServiceGetPromotionEvents2Request
{
    public required string OrganizationId { get; init; }

    public required AkuityKargoV1GetPromotionEventsRequest Body { get; init; }
}
