using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceCreateManagedSecret operation.
/// </summary>
public sealed record ArgoCdServiceCreateManagedSecretRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1CreateManagedSecretRequest Body { get; init; }
}
