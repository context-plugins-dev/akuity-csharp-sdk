using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceCreateInstance1 operation.
/// </summary>
public sealed record ArgoCdServiceCreateInstance1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required AkuityArgocdV1CreateInstanceRequest Body { get; init; }
}
