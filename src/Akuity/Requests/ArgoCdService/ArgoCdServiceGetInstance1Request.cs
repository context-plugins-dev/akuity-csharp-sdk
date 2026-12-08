using Akuity.Models.Enums;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstance1 operation.
/// </summary>
public sealed record ArgoCdServiceGetInstance1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }

    public AkuityTypesIdV1Type? IdType { get; init; }
}
