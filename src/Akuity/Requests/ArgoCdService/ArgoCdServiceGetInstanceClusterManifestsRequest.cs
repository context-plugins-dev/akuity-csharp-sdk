namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceClusterManifests operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceClusterManifestsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public bool? OfflineInstallation { get; init; }

    public bool? SkipNamespace { get; init; }

    public string? WorkspaceId { get; init; }
}
