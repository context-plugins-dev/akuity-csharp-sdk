using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceCreateInstanceRepo operation.
/// </summary>
public sealed record ArgoCdServiceCreateInstanceRepoRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1CreateInstanceRepoRequest Body { get; init; }
}
