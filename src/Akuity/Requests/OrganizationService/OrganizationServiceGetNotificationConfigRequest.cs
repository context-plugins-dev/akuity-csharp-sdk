namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceGetNotificationConfig operation.
/// </summary>
public sealed record OrganizationServiceGetNotificationConfigRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }
}
