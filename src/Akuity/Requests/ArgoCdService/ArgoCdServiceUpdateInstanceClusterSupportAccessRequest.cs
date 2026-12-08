using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceClusterSupportAccess operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceClusterSupportAccessRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceClusterSupportAccessRequest Body { get; init; }
}
