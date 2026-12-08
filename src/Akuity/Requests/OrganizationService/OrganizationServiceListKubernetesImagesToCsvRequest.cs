using System.Collections.Generic;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesImagesToCsv operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesImagesToCsvRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public string? OrderBy { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }

    public string? NameContains { get; init; }

    public string? Digest { get; init; }
}
