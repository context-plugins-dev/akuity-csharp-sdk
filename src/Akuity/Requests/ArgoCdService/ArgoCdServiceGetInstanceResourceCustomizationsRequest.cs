namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceResourceCustomizations operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceResourceCustomizationsRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
