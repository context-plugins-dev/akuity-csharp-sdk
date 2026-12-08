using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListAddonMarketplaceInstalls1 operation.
/// </summary>
public sealed record ArgoCdServiceListAddonMarketplaceInstalls1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required AkuityArgocdV1ListAddonMarketplaceInstallsRequest Body { get; init; }
}
