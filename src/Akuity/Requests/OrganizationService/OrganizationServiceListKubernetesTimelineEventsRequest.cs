using System.Collections.Generic;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesTimelineEvents operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesTimelineEventsRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public IReadOnlyList<string>? Namespaces { get; init; }

    public IReadOnlyList<string>? TimelineResourceIds { get; init; }

    public IReadOnlyList<string>? ApplicationNames { get; init; }
}
