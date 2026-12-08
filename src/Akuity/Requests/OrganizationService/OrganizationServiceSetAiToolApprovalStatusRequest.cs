using Akuity.Models;

namespace Akuity.Requests.OrganizationService;

/// <summary>
/// The inputs of the OrganizationServiceSetAiToolApprovalStatus operation.
/// </summary>
public sealed record OrganizationServiceSetAiToolApprovalStatusRequest
{
    public required string OrganizationId { get; init; }

    public required string ConversationId { get; init; }

    public required string ToolCallId { get; init; }

    public required AkuityOrganizationV1SetAiToolApprovalStatusRequest Body { get; init; }
}
