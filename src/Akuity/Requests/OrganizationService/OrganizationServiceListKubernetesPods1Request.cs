using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesPods1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesPods1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public IReadOnlyList<AkuityOrganizationV1PodGroupBy>? GroupBy { get; init; }

    public AkuityOrganizationV1PodFiller? Filler { get; init; }
}
