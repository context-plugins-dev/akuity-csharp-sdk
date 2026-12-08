namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceNotificationCatalog1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceNotificationCatalog1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}
