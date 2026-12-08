namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceDeleteInstance operation.
/// </summary>
public sealed record KargoServiceDeleteInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
