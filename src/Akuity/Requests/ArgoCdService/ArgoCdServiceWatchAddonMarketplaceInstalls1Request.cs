namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchAddonMarketplaceInstalls1 operation.
/// </summary>
public sealed record ArgoCdServiceWatchAddonMarketplaceInstalls1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? WorkspaceId { get; init; }
}
