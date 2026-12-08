using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpsertInstanceAccount operation.
/// </summary>
public sealed record ArgoCdServiceUpsertInstanceAccountRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Name { get; init; }

    public required AkuityArgocdV1UpsertInstanceAccountRequest Body { get; init; }
}
