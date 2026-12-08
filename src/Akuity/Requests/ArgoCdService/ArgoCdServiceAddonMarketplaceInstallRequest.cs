using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceAddonMarketplaceInstall operation.
/// </summary>
public sealed record ArgoCdServiceAddonMarketplaceInstallRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1AddonMarketplaceInstallRequest Body { get; init; }
}
