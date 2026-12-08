using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1KubernetesPodStatus>))]
public sealed class AkuityOrganizationV1KubernetesPodStatus : OpenStringEnum<AkuityOrganizationV1KubernetesPodStatus>
{
    private AkuityOrganizationV1KubernetesPodStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1KubernetesPodStatus KubernetesPodStatusUnspecified = new(
        "KUBERNETES_POD_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1KubernetesPodStatus KubernetesPodStatusPending = new(
        "KUBERNETES_POD_STATUS_PENDING");

    public static readonly AkuityOrganizationV1KubernetesPodStatus KubernetesPodStatusRunning = new(
        "KUBERNETES_POD_STATUS_RUNNING");

    public static readonly AkuityOrganizationV1KubernetesPodStatus KubernetesPodStatusSucceeded = new(
        "KUBERNETES_POD_STATUS_SUCCEEDED");

    public static readonly AkuityOrganizationV1KubernetesPodStatus KubernetesPodStatusFailed = new(
        "KUBERNETES_POD_STATUS_FAILED");

    public TResult Match<TResult>(Func<TResult> onKubernetesPodStatusUnspecified,
        Func<TResult> onKubernetesPodStatusPending,
        Func<TResult> onKubernetesPodStatusRunning,
        Func<TResult> onKubernetesPodStatusSucceeded,
        Func<TResult> onKubernetesPodStatusFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KubernetesPodStatusUnspecified => onKubernetesPodStatusUnspecified(),
            _ when this == KubernetesPodStatusPending => onKubernetesPodStatusPending(),
            _ when this == KubernetesPodStatusRunning => onKubernetesPodStatusRunning(),
            _ when this == KubernetesPodStatusSucceeded => onKubernetesPodStatusSucceeded(),
            _ when this == KubernetesPodStatusFailed => onKubernetesPodStatusFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onKubernetesPodStatusUnspecified,
        Action onKubernetesPodStatusPending,
        Action onKubernetesPodStatusRunning,
        Action onKubernetesPodStatusSucceeded,
        Action onKubernetesPodStatusFailed,
        Action<string> otherwise)
    {
        if (this == KubernetesPodStatusUnspecified) onKubernetesPodStatusUnspecified();
        else if (this == KubernetesPodStatusPending) onKubernetesPodStatusPending();
        else if (this == KubernetesPodStatusRunning) onKubernetesPodStatusRunning();
        else if (this == KubernetesPodStatusSucceeded) onKubernetesPodStatusSucceeded();
        else if (this == KubernetesPodStatusFailed) onKubernetesPodStatusFailed();
        else otherwise(Value);
    }
}
