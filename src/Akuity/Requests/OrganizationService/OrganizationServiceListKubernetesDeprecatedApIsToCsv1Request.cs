using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesDeprecatedApIsToCsv1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesDeprecatedApIsToCsv1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public string? OrderBy { get; init; }

    public string? Group { get; init; }

    public string? Version { get; init; }

    public string? Kind { get; init; }

    public long? Limit { get; init; }

    public long? Offset { get; init; }

    public string? ApiVersionContains { get; init; }

    public AkuityTypesK8SV1DeprecatedInfoSeverity? Severity { get; init; }
}
