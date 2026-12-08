namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetClusterApiServerCaData operation.
/// </summary>
public sealed record ArgoCdServiceGetClusterApiServerCaDataRequest
{
    public required string OrganizationId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterName { get; init; }

    public string? Server { get; init; }

    public string? WorkspaceId { get; init; }
}
