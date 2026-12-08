namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceNotificationSettings2 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceNotificationSettings2Request
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
