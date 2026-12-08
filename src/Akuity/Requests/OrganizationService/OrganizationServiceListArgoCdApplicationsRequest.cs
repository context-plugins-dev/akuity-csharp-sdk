using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListArgoCdApplications operation.
/// </summary>
public sealed record OrganizationServiceListArgoCdApplicationsRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public AkuityOrganizationV1ApplicationFiller? Filler { get; init; }

    public string? ClusterLabelSelector { get; init; }

    public string? Search { get; init; }

    public IReadOnlyList<AkuityOrganizationV1ApplicationGroupBy>? GroupBy { get; init; }
}
