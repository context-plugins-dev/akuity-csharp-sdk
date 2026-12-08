namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceAppsetSecret1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceAppsetSecret1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}
