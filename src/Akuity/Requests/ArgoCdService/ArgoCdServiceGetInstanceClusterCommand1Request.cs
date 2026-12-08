using Akuity.Models.Enums;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceClusterCommand1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceClusterCommand1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public string? LocationOrigin { get; init; }

    public bool? Offline { get; init; }

    public string? Type { get; init; }

    public bool? SkipNamespace { get; init; }

    public AkuityArgocdV1ClusterCommandFor? CommandFor { get; init; }
}
