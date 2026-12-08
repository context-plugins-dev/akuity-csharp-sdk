namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstances2 operation.
/// </summary>
public sealed record ArgoCdServiceListInstances2Request
{
    public required string OrganizationId { get; init; }

    public string? WorkspaceId { get; init; }
}
