namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesNode1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesNode1Request
{
    public required string OrganizationId { get; init; }

    public required string NodeId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}
