namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesEnabledClusters operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesEnabledClustersRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public bool? HasDeprecatedApis { get; init; }
}
