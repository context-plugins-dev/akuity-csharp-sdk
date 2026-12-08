namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceNotificationSettings1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceNotificationSettings1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}
