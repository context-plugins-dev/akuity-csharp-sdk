namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesContainer1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesContainer1Request
{
    public required string OrganizationId { get; init; }

    public required string ContainerId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}
