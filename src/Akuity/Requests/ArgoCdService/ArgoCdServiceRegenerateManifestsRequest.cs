using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceRegenerateManifests operation.
/// </summary>
public sealed record ArgoCdServiceRegenerateManifestsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1RegenerateManifestsRequest Body { get; init; }
}
