namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesNamespaceDetail1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesNamespaceDetail1Request
{
    public required string OrganizationId { get; init; }

    public required string NamespaceId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}
