using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceUpdateKargoInstanceWorkspace operation.
/// </summary>
public sealed record KargoServiceUpdateKargoInstanceWorkspaceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityKargoV1UpdateKargoInstanceWorkspaceRequest Body { get; init; }
}
