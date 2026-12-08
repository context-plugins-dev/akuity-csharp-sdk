using System.Collections.Generic;
using Akuity.Models.Enums;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListNotificationConfigs operation.
/// </summary>
public sealed record OrganizationServiceListNotificationConfigsRequest
{
    public required string OrganizationId { get; init; }

    public string? Limit { get; init; }

    public string? Offset { get; init; }

    public IReadOnlyList<AkuityOrganizationV1DeliveryMethod>? DeliveryMethods { get; init; }
}
