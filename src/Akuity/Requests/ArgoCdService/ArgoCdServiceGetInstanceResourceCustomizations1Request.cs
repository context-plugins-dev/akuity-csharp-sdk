namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceResourceCustomizations1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceResourceCustomizations1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}
