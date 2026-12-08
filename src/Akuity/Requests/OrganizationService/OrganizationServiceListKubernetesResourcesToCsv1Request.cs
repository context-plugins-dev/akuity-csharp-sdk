using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesResourcesToCsv1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesResourcesToCsv1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public IReadOnlyList<string>? Namespaces { get; init; }

    public string? Kind { get; init; }

    public string? Group { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }

    public string? OwnerId { get; init; }

    public string? NameContains { get; init; }

    public string? OrderBy { get; init; }

    public string? Version { get; init; }

    public string? Where { get; init; }

    public bool? HasDeletionTimestamp { get; init; }

    public bool? TreeView { get; init; }

    public string? Name { get; init; }

    public string? TreeViewNameContains { get; init; }

    public IReadOnlyList<string>? TreeViewResourceKinds { get; init; }

    public IReadOnlyList<AkuityOrganizationV1HealthStatus>? TreeViewHealthStatuses { get; init; }

    public IReadOnlyList<AkuityOrganizationV1HealthStatus>? HealthStatuses { get; init; }

    public IReadOnlyList<string>? Labels { get; init; }

    public IReadOnlyList<string>? Annotations { get; init; }
}
