namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesClusterDetail operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesClusterDetailRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string ClusterId { get; init; }
}
