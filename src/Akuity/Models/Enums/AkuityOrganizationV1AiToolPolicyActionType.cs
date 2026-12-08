using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1AiToolPolicyActionType>))]
public sealed class AkuityOrganizationV1AiToolPolicyActionType : OpenStringEnum<AkuityOrganizationV1AiToolPolicyActionType>
{
    private AkuityOrganizationV1AiToolPolicyActionType(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1AiToolPolicyActionType AiToolPolicyActionTypeUnspecified = new(
        "AI_TOOL_POLICY_ACTION_TYPE_UNSPECIFIED");

    public static readonly AkuityOrganizationV1AiToolPolicyActionType AiToolPolicyActionTypeMutable = new(
        "AI_TOOL_POLICY_ACTION_TYPE_MUTABLE");

    public static readonly AkuityOrganizationV1AiToolPolicyActionType AiToolPolicyActionTypeReadonly = new(
        "AI_TOOL_POLICY_ACTION_TYPE_READONLY");

    public TResult Match<TResult>(Func<TResult> onAiToolPolicyActionTypeUnspecified,
        Func<TResult> onAiToolPolicyActionTypeMutable,
        Func<TResult> onAiToolPolicyActionTypeReadonly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AiToolPolicyActionTypeUnspecified => onAiToolPolicyActionTypeUnspecified(),
            _ when this == AiToolPolicyActionTypeMutable => onAiToolPolicyActionTypeMutable(),
            _ when this == AiToolPolicyActionTypeReadonly => onAiToolPolicyActionTypeReadonly(),
            _ => otherwise(Value)
        };

    public void Match(Action onAiToolPolicyActionTypeUnspecified,
        Action onAiToolPolicyActionTypeMutable,
        Action onAiToolPolicyActionTypeReadonly,
        Action<string> otherwise)
    {
        if (this == AiToolPolicyActionTypeUnspecified) onAiToolPolicyActionTypeUnspecified();
        else if (this == AiToolPolicyActionTypeMutable) onAiToolPolicyActionTypeMutable();
        else if (this == AiToolPolicyActionTypeReadonly) onAiToolPolicyActionTypeReadonly();
        else otherwise(Value);
    }
}
