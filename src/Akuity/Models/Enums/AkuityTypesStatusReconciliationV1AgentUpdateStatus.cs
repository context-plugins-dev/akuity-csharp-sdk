using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesStatusReconciliationV1AgentUpdateStatus>))]
public sealed class AkuityTypesStatusReconciliationV1AgentUpdateStatus : OpenStringEnum<AkuityTypesStatusReconciliationV1AgentUpdateStatus>
{
    private AkuityTypesStatusReconciliationV1AgentUpdateStatus(string value) : base(value)
    {
    }

    public static readonly AkuityTypesStatusReconciliationV1AgentUpdateStatus AgentUpdateStatusUnspecified = new(
        "AGENT_UPDATE_STATUS_UNSPECIFIED");

    public static readonly AkuityTypesStatusReconciliationV1AgentUpdateStatus AgentUpdateStatusUpdated = new(
        "AGENT_UPDATE_STATUS_UPDATED");

    public static readonly AkuityTypesStatusReconciliationV1AgentUpdateStatus AgentUpdateStatusInProgress = new(
        "AGENT_UPDATE_STATUS_IN_PROGRESS");

    public static readonly AkuityTypesStatusReconciliationV1AgentUpdateStatus AgentUpdateStatusDelayed = new(
        "AGENT_UPDATE_STATUS_DELAYED");

    public TResult Match<TResult>(Func<TResult> onAgentUpdateStatusUnspecified,
        Func<TResult> onAgentUpdateStatusUpdated,
        Func<TResult> onAgentUpdateStatusInProgress,
        Func<TResult> onAgentUpdateStatusDelayed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AgentUpdateStatusUnspecified => onAgentUpdateStatusUnspecified(),
            _ when this == AgentUpdateStatusUpdated => onAgentUpdateStatusUpdated(),
            _ when this == AgentUpdateStatusInProgress => onAgentUpdateStatusInProgress(),
            _ when this == AgentUpdateStatusDelayed => onAgentUpdateStatusDelayed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgentUpdateStatusUnspecified,
        Action onAgentUpdateStatusUpdated,
        Action onAgentUpdateStatusInProgress,
        Action onAgentUpdateStatusDelayed,
        Action<string> otherwise)
    {
        if (this == AgentUpdateStatusUnspecified) onAgentUpdateStatusUnspecified();
        else if (this == AgentUpdateStatusUpdated) onAgentUpdateStatusUpdated();
        else if (this == AgentUpdateStatusInProgress) onAgentUpdateStatusInProgress();
        else if (this == AgentUpdateStatusDelayed) onAgentUpdateStatusDelayed();
        else otherwise(Value);
    }
}
