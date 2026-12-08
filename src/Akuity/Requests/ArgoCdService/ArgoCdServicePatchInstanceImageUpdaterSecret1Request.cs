using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServicePatchInstanceImageUpdaterSecret1 operation.
/// </summary>
public sealed record ArgoCdServicePatchInstanceImageUpdaterSecret1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest Body { get; init; }
}
