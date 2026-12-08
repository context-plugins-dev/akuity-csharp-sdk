namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetKargoInstance operation.
/// </summary>
public sealed record KargoServiceGetKargoInstanceRequest
{
    public required string OrganizationId { get; init; }

    public required string Name { get; init; }

    public string? WorkspaceId { get; init; }
}
