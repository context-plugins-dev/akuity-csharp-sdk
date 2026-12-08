namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceDeleteInstanceAccount operation.
/// </summary>
public sealed record ArgoCdServiceDeleteInstanceAccountRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public required string Name { get; init; }

    public string? WorkspaceId { get; init; }
}
