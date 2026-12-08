namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetNotificationDeliveryHistoryDetail operation.
/// </summary>
public sealed record OrganizationServiceGetNotificationDeliveryHistoryDetailRequest
{
    public required string OrganizationId { get; init; }

    public required string ConfigId { get; init; }

    public required string Id { get; init; }
}
