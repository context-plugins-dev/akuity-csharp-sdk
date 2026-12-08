using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServicePatchInstanceNotificationSecret operation.
/// </summary>
public sealed record ArgoCdServicePatchInstanceNotificationSecretRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1PatchInstanceNotificationSecretRequest Body { get; init; }
}
