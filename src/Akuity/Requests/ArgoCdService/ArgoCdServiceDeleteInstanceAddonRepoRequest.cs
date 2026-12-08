namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceDeleteInstanceAddonRepo operation.
/// </summary>
public sealed record ArgoCdServiceDeleteInstanceAddonRepoRequest
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public required string InstanceId { get; init; }

    public required string Id { get; init; }
}
