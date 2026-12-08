using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceClustersAgentVersion operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceClustersAgentVersionRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1UpdateInstanceClustersAgentVersionRequest Body { get; init; }
}
