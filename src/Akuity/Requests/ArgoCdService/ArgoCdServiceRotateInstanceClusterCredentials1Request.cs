using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRotateInstanceClusterCredentials1 operation.
/// </summary>
public sealed record ArgoCdServiceRotateInstanceClusterCredentials1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1RotateInstanceClusterCredentialsRequest Body { get; init; }
}
