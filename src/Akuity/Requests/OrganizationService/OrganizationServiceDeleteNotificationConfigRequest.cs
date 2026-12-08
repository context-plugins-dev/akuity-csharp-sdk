namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceDeleteNotificationConfig operation.
/// </summary>
public sealed record OrganizationServiceDeleteNotificationConfigRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }
}
