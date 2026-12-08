namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesEnabledClusters1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesEnabledClusters1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public bool? HasDeprecatedApis { get; init; }
}
