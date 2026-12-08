namespace Akuity.Requests.KargoService;

/// <summary>
/// The inputs of the KargoServiceDeleteInstanceAgent1 operation.
/// </summary>
public sealed record KargoServiceDeleteInstanceAgent1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }
}
