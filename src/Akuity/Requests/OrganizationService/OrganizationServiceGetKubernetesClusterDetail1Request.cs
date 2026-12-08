namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesClusterDetail1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesClusterDetail1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string ClusterId { get; init; }
}
