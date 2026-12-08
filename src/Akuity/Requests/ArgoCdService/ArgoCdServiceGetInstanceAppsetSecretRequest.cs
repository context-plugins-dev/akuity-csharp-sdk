namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetInstanceAppsetSecret operation.
/// </summary>
public sealed record ArgoCdServiceGetInstanceAppsetSecretRequest
{
    public required string OrganizationId { get; init; }

    public required string Id { get; init; }

    public string? WorkspaceId { get; init; }
}
