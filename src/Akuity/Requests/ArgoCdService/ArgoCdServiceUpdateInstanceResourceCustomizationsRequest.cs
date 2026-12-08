using Akuity.Models;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceUpdateInstanceResourceCustomizations operation.
/// </summary>
public sealed record ArgoCdServiceUpdateInstanceResourceCustomizationsRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public required AkuityArgocdV1UpdateInstanceResourceCustomizationsRequest Body { get; init; }
}
