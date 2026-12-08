using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServicePatchInstanceSecret operation.
/// </summary>
public sealed record ArgoCdServicePatchInstanceSecretRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1PatchInstanceSecretRequest Body { get; init; }
}
