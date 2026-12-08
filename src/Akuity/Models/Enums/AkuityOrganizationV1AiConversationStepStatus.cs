using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1AiConversationStepStatus>))]
public sealed class AkuityOrganizationV1AiConversationStepStatus : OpenStringEnum<AkuityOrganizationV1AiConversationStepStatus>
{
    private AkuityOrganizationV1AiConversationStepStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1AiConversationStepStatus AiConversationStepStatusUnspecified = new(
        "AI_CONVERSATION_STEP_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1AiConversationStepStatus AiConversationStepStatusRunning = new(
        "AI_CONVERSATION_STEP_STATUS_RUNNING");

    public static readonly AkuityOrganizationV1AiConversationStepStatus AiConversationStepStatusFailed = new(
        "AI_CONVERSATION_STEP_STATUS_FAILED");

    public static readonly AkuityOrganizationV1AiConversationStepStatus AiConversationStepStatusSucceeded = new(
        "AI_CONVERSATION_STEP_STATUS_SUCCEEDED");

    public static readonly AkuityOrganizationV1AiConversationStepStatus AiConversationStepStatusPendingApproval = new(
        "AI_CONVERSATION_STEP_STATUS_PENDING_APPROVAL");

    public TResult Match<TResult>(Func<TResult> onAiConversationStepStatusUnspecified,
        Func<TResult> onAiConversationStepStatusRunning,
        Func<TResult> onAiConversationStepStatusFailed,
        Func<TResult> onAiConversationStepStatusSucceeded,
        Func<TResult> onAiConversationStepStatusPendingApproval,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AiConversationStepStatusUnspecified => onAiConversationStepStatusUnspecified(),
            _ when this == AiConversationStepStatusRunning => onAiConversationStepStatusRunning(),
            _ when this == AiConversationStepStatusFailed => onAiConversationStepStatusFailed(),
            _ when this == AiConversationStepStatusSucceeded => onAiConversationStepStatusSucceeded(),
            _ when this == AiConversationStepStatusPendingApproval => onAiConversationStepStatusPendingApproval(),
            _ => otherwise(Value)
        };

    public void Match(Action onAiConversationStepStatusUnspecified,
        Action onAiConversationStepStatusRunning,
        Action onAiConversationStepStatusFailed,
        Action onAiConversationStepStatusSucceeded,
        Action onAiConversationStepStatusPendingApproval,
        Action<string> otherwise)
    {
        if (this == AiConversationStepStatusUnspecified) onAiConversationStepStatusUnspecified();
        else if (this == AiConversationStepStatusRunning) onAiConversationStepStatusRunning();
        else if (this == AiConversationStepStatusFailed) onAiConversationStepStatusFailed();
        else if (this == AiConversationStepStatusSucceeded) onAiConversationStepStatusSucceeded();
        else if (this == AiConversationStepStatusPendingApproval) onAiConversationStepStatusPendingApproval();
        else otherwise(Value);
    }
}
