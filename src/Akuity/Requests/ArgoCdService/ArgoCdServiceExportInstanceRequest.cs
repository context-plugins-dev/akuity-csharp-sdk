using Akuity.Models.Enums;

namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceExportInstance operation.
/// </summary>
public sealed record ArgoCdServiceExportInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public AkuityTypesIdV1Type? IdType { get; init; }

    public string? WorkspaceId { get; init; }
}
