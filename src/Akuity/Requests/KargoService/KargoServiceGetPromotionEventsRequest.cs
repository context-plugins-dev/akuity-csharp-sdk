using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetPromotionEvents operation.
/// </summary>
public sealed record KargoServiceGetPromotionEventsRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityKargoV1GetPromotionEventsRequest Body { get; init; }
}
