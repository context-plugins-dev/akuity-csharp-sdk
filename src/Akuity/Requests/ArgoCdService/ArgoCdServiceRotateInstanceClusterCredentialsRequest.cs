using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRotateInstanceClusterCredentials operation.
/// </summary>
public sealed record ArgoCdServiceRotateInstanceClusterCredentialsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1RotateInstanceClusterCredentialsRequest Body { get; init; }
}
