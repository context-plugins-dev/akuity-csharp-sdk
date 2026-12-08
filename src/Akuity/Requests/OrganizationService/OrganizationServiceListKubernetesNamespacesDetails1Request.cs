using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListKubernetesNamespacesDetails1 operation.
/// </summary>
public sealed record OrganizationServiceListKubernetesNamespacesDetails1Request
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public IReadOnlyList<string>? ClusterIds { get; init; }

    public IReadOnlyList<AkuityOrganizationV1NamespaceGroupBy>? GroupBy { get; init; }

    public AkuityOrganizationV1NamespaceFiller? Filler { get; init; }
}
