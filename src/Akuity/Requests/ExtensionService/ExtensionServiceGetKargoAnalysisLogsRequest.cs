namespace Akuity.Requests.ExtensionService;

/// <summary>
/// The inputs of the ExtensionServiceGetKargoAnalysisLogs operation.
/// </summary>
public sealed record ExtensionServiceGetKargoAnalysisLogsRequest
{
    public required string ProjectName { get; init; }

    public required string AnalysisRun { get; init; }

    public required string Shard { get; init; }

    public required string JobNamespace { get; init; }

    public required string JobName { get; init; }

    public required string ContainerName { get; init; }
}
