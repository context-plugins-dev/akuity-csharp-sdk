using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServicePatchInstanceImageUpdaterSecret operation.
/// </summary>
public sealed record ArgoCdServicePatchInstanceImageUpdaterSecretRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1PatchInstanceImageUpdaterSecretRequest Body { get; init; }
}
