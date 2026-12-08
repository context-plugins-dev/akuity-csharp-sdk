using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceSetAiToolApprovalStatus1 operation.
/// </summary>
public sealed record OrganizationServiceSetAiToolApprovalStatus1Request
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required string ToolCallId { get; init; }

    public required AkuityOrganizationV1SetAiToolApprovalStatusRequest Body { get; init; }
}
