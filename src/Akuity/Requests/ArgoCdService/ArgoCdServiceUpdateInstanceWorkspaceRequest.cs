using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceWorkspace operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceWorkspaceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceWorkspaceRequest Body { get; init; }
}
