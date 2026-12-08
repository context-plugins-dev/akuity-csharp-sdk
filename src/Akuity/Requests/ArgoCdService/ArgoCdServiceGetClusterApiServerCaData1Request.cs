namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceGetClusterApiServerCaData1 operation.
/// </summary>
public sealed record ArgoCdServiceGetClusterApiServerCaData1Request
{
    public required string OrganizationId { get; init; }

    public required string WorkspaceId { get; init; }

    public string? InstanceId { get; init; }

    public string? ClusterName { get; init; }

    public string? Server { get; init; }
}
