using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceAddonMarketplaceInstall1 operation.
/// </summary>
public sealed record ArgoCdServiceAddonMarketplaceInstall1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1AddonMarketplaceInstallRequest Body { get; init; }
}
