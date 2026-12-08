namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceExportKargoInstance operation.
/// </summary>
public sealed record KargoServiceExportKargoInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}
