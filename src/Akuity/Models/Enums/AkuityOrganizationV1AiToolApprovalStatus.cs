using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1AiToolApprovalStatus>))]
public sealed class AkuityOrganizationV1AiToolApprovalStatus : OpenStringEnum<AkuityOrganizationV1AiToolApprovalStatus>
{
    private AkuityOrganizationV1AiToolApprovalStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1AiToolApprovalStatus AiToolApprovalStatusUnspecified = new(
        "AI_TOOL_APPROVAL_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1AiToolApprovalStatus AiToolApprovalStatusApproved = new(
        "AI_TOOL_APPROVAL_STATUS_APPROVED");

    public static readonly AkuityOrganizationV1AiToolApprovalStatus AiToolApprovalStatusRejected = new(
        "AI_TOOL_APPROVAL_STATUS_REJECTED");

    public TResult Match<TResult>(Func<TResult> onAiToolApprovalStatusUnspecified,
        Func<TResult> onAiToolApprovalStatusApproved,
        Func<TResult> onAiToolApprovalStatusRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AiToolApprovalStatusUnspecified => onAiToolApprovalStatusUnspecified(),
            _ when this == AiToolApprovalStatusApproved => onAiToolApprovalStatusApproved(),
            _ when this == AiToolApprovalStatusRejected => onAiToolApprovalStatusRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onAiToolApprovalStatusUnspecified,
        Action onAiToolApprovalStatusApproved,
        Action onAiToolApprovalStatusRejected,
        Action<string> otherwise)
    {
        if (this == AiToolApprovalStatusUnspecified) onAiToolApprovalStatusUnspecified();
        else if (this == AiToolApprovalStatusApproved) onAiToolApprovalStatusApproved();
        else if (this == AiToolApprovalStatusRejected) onAiToolApprovalStatusRejected();
        else otherwise(Value);
    }
}
