namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesNamespaceDetail operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesNamespaceDetailRequest
{
    public required string OrganizationId { get; init; }

    public required string NamespaceId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}
