using System.Collections.Generic;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesNamespaces1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesNamespaces1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public string? NodeName { get; init; }
}
