using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServicePatchInstanceAppsetSecret1 operation.
/// </summary>
public sealed record ArgoCdServicePatchInstanceAppsetSecret1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1PatchInstanceAppsetSecretRequest Body { get; init; }
}
