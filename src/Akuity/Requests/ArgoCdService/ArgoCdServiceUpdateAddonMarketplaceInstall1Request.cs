using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateAddonMarketplaceInstall1 operation.
/// </summary>
public sealed record ArgoCdServiceUpdateAddonMarketplaceInstall1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateAddonMarketplaceInstallRequest Body { get; init; }
}
