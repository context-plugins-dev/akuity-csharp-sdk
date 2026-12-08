using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceCreateKargoInstance operation.
/// </summary>
public sealed record KargoServiceCreateKargoInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityKargoV1CreateKargoInstanceRequest Body { get; init; }
}
