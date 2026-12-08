using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesContainersToCsv1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesContainersToCsv1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public string? PodId { get; init; }

    public string? OrderBy { get; init; }

    public string? Image { get; init; }

    public string? ImageTag { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }

    public string? NameContains { get; init; }

    public AkuityOrganizationV1ContainerStatus? Status { get; init; }

    public AkuityOrganizationV1ContainerType? Type { get; init; }

    public string? ImageDigest { get; init; }

    public string? Namespace { get; init; }

    public string? PodName { get; init; }
}
