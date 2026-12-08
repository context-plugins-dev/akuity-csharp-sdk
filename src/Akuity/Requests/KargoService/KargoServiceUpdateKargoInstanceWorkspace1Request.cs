using Akuity.Models;

namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceUpdateKargoInstanceWorkspace1 operation.
/// </summary>
public sealed record KargoServiceUpdateKargoInstanceWorkspace1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityKargoV1UpdateKargoInstanceWorkspaceRequest Body { get; init; }
}
