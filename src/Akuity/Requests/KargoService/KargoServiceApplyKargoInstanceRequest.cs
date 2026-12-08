using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceApplyKargoInstance operation.
/// </summary>
public sealed record KargoServiceApplyKargoInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityKargoV1ApplyKargoInstanceRequest Body { get; init; }
}
