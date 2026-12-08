namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceGetKargoInstance1 operation.
/// </summary>
public sealed record KargoServiceGetKargoInstance1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Name { get; init; }
}
