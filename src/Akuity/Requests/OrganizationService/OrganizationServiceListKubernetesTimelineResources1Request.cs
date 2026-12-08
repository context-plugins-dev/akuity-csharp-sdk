using System.Collections.Generic;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesTimelineResources1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesTimelineResources1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public IReadOnlyList<string>? Namespaces { get; init; }

    public string? Group { get; init; }

    public string? Kind { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }
}
