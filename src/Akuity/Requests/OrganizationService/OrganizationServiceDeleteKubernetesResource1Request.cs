namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteKubernetesResource1 operation.
/// </summary>
public sealed record OrganizationServiceDeleteKubernetesResource1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string ClusterId { get; init; }

    public required string ResourceId { get; init; }
}
