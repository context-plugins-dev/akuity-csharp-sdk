using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetPromotionEvents1 operation.
/// </summary>
public sealed record KargoServiceGetPromotionEvents1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required AkuityKargoV1GetPromotionEventsRequest Body { get; init; }
}
