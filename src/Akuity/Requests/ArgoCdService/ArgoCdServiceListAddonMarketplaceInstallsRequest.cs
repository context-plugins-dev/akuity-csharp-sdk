using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListAddonMarketplaceInstalls operation.
/// </summary>
public sealed record ArgoCdServiceListAddonMarketplaceInstallsRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1ListAddonMarketplaceInstallsRequest Body { get; init; }
}
