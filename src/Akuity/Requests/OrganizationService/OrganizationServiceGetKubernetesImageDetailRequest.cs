namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesImageDetail operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesImageDetailRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }

    public string? ImageId { get; init; }
}
