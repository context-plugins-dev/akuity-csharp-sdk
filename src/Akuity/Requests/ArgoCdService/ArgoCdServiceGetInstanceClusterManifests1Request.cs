namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceClusterManifests1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceClusterManifests1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public bool? OfflineInstallation { get; init; }

    public bool? SkipNamespace { get; init; }
}
