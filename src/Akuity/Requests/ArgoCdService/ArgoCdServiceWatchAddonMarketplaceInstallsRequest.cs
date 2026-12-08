namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchAddonMarketplaceInstalls operation.
/// </summary>
public sealed record ArgoCdServiceWatchAddonMarketplaceInstallsRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }
}
