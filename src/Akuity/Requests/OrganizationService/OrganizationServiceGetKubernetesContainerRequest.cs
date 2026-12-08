namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesContainer operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesContainerRequest
{
    public required string OrganizationId { get; init; }

    public required string ContainerId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}
