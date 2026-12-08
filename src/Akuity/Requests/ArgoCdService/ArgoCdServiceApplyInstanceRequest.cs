using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceApplyInstance operation.
/// </summary>
public sealed record ArgoCdServiceApplyInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1ApplyInstanceRequest Body { get; init; }
}
