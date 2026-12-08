using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesNodes operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesNodesRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public IReadOnlyList<AkuityOrganizationV1NodeGroupBy>? GroupBy { get; init; }

    public AkuityOrganizationV1NodeFiller? Filler { get; init; }
}
