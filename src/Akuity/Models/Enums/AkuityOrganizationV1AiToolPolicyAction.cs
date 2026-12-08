using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1AiToolPolicyAction>))]
public sealed class AkuityOrganizationV1AiToolPolicyAction : OpenStringEnum<AkuityOrganizationV1AiToolPolicyAction>
{
    private AkuityOrganizationV1AiToolPolicyAction(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1AiToolPolicyAction AiToolPolicyActionUnspecified = new(
        "AI_TOOL_POLICY_ACTION_UNSPECIFIED");

    public static readonly AkuityOrganizationV1AiToolPolicyAction AiToolPolicyActionApprove = new(
        "AI_TOOL_POLICY_ACTION_APPROVE");

    public static readonly AkuityOrganizationV1AiToolPolicyAction AiToolPolicyActionRequireApproval = new(
        "AI_TOOL_POLICY_ACTION_REQUIRE_APPROVAL");

    public TResult Match<TResult>(Func<TResult> onAiToolPolicyActionUnspecified,
        Func<TResult> onAiToolPolicyActionApprove,
        Func<TResult> onAiToolPolicyActionRequireApproval,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AiToolPolicyActionUnspecified => onAiToolPolicyActionUnspecified(),
            _ when this == AiToolPolicyActionApprove => onAiToolPolicyActionApprove(),
            _ when this == AiToolPolicyActionRequireApproval => onAiToolPolicyActionRequireApproval(),
            _ => otherwise(Value)
        };

    public void Match(Action onAiToolPolicyActionUnspecified,
        Action onAiToolPolicyActionApprove,
        Action onAiToolPolicyActionRequireApproval,
        Action<string> otherwise)
    {
        if (this == AiToolPolicyActionUnspecified) onAiToolPolicyActionUnspecified();
        else if (this == AiToolPolicyActionApprove) onAiToolPolicyActionApprove();
        else if (this == AiToolPolicyActionRequireApproval) onAiToolPolicyActionRequireApproval();
        else otherwise(Value);
    }
}
