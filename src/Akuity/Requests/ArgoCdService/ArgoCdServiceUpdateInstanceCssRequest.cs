using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceCss operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceCssRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceCssRequest Body { get; init; }
}
