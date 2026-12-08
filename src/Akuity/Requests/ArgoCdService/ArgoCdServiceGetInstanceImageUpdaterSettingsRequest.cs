namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceImageUpdaterSettings operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceImageUpdaterSettingsRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
