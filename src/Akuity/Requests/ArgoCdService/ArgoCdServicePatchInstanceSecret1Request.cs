using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServicePatchInstanceSecret1 operation.
/// </summary>
public sealed record ArgoCdServicePatchInstanceSecret1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1PatchInstanceSecretRequest Body { get; init; }
}
