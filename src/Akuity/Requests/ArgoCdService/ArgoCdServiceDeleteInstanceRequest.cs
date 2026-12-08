namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceDeleteInstance operation.
/// </summary>
public sealed record ArgoCdServiceDeleteInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
