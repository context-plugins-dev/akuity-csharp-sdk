using System.Collections.Generic;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesAuditLogs1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesAuditLogs1Request
{
    public required string OrganizationId { get; init; }

    public required string ResourceId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterId { get; init; }

    public IReadOnlyList<string>? ActorId { get; init; }

    public IReadOnlyList<string>? Action { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }
}
