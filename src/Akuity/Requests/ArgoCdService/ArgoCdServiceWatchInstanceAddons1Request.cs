namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceWatchInstanceAddons1 operation.
/// </summary>
public sealed record ArgoCdServiceWatchInstanceAddons1Request
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? WorkspaceId { get; init; }

    public string? AddonId { get; init; }
}
