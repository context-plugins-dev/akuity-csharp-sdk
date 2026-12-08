namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceNotificationSettings operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceNotificationSettingsRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
