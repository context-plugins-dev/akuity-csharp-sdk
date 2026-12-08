namespace Akuity.Requests.ArgoCdService;

/// <summary>
/// The inputs of the ArgoCdServiceListInstanceAccounts operation.
/// </summary>
public sealed record ArgoCdServiceListInstanceAccountsRequest
{
    public required string OrganizationId { get; init; }

    public required string InstanceId { get; init; }

    public string? WorkspaceId { get; init; }
}
