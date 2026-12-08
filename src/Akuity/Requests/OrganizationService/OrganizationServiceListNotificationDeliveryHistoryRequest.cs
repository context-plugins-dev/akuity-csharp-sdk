namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceListNotificationDeliveryHistory operation.
/// </summary>
public sealed record OrganizationServiceListNotificationDeliveryHistoryRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? Limit { get; init; }

    public string? Offset { get; init; }
}
