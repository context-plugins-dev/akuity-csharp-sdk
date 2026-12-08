using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceCreateInstance operation.
/// </summary>
public sealed record ArgoCdServiceCreateInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required AkuityArgocdV1CreateInstanceRequest Body { get; init; }
}
