namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchInstanceAddonRepos1 operation.
/// </summary>
public sealed record ArgoCdServiceWatchInstanceAddonRepos1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? WorkspaceId { get; init; }

    public string? AddonRepoId { get; init; }
}
