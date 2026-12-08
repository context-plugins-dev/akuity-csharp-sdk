using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateManagedSecret operation.
/// </summary>
public sealed record ArgoCdServiceUpdateManagedSecretRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Name { get; init; }

    public required AkuityArgocdV1UpdateManagedSecretRequest Body { get; init; }
}
