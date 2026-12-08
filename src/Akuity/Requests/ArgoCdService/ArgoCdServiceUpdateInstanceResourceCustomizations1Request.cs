using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceResourceCustomizations1 operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceResourceCustomizations1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest Body { get; init; }
}
