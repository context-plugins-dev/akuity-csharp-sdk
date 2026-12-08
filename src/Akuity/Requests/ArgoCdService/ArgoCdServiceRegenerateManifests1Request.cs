using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRegenerateManifests1 operation.
/// </summary>
public sealed record ArgoCdServiceRegenerateManifests1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1RegenerateManifestsRequest Body { get; init; }
}
