namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesEvents1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesEvents1Request
{
    public required string OrganizationId { get; init; }

    public required string ResourceId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }
}
