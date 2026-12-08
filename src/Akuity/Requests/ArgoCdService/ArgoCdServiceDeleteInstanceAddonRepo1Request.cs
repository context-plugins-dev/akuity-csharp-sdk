namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceDeleteInstanceAddonRepo1 operation.
/// </summary>
public sealed record ArgoCdServiceDeleteInstanceAddonRepo1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
