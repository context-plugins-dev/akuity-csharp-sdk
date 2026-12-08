namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceDeleteInstanceAddon2 operation.
/// </summary>
public sealed record ArgoCdServiceDeleteInstanceAddon2Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }

    public string? InstanceName { get; init; }
}
