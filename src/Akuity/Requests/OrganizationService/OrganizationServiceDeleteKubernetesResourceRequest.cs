namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteKubernetesResource operation.
/// </summary>
public sealed record OrganizationServiceDeleteKubernetesResourceRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string ClusterId { get; init; }

    public required string ResourceId { get; init; }
}
