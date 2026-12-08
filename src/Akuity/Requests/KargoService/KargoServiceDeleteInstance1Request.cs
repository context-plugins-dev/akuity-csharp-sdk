namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceDeleteInstance1 operation.
/// </summary>
public sealed record KargoServiceDeleteInstance1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string Id { get; init; }
}
