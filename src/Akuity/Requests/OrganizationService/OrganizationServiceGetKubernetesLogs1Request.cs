namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetKubernetesLogs1 operation.
/// </summary>
public sealed record OrganizationServiceGetKubernetesLogs1Request
{
    public required string OrganizationId { get; init; }

    public required string ResourceId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }

    public string? SinceSeconds { get; init; }

    public string? TailLines { get; init; }

    public bool? Follow { get; init; }

    public bool? Previous { get; init; }

    public string? Filter { get; init; }
}
