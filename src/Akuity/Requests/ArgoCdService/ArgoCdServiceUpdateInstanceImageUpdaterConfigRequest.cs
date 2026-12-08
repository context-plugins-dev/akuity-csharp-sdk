using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceImageUpdaterConfig operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceImageUpdaterConfigRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceImageUpdaterConfigRequest Body { get; init; }
}
