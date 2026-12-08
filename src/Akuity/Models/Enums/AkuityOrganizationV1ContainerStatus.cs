using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1ContainerStatus>))]
public sealed class AkuityOrganizationV1ContainerStatus : OpenStringEnum<AkuityOrganizationV1ContainerStatus>
{
    private AkuityOrganizationV1ContainerStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1ContainerStatus ContainerStatusUnspecified = new(
        "CONTAINER_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1ContainerStatus ContainerStatusRunning = new("CONTAINER_STATUS_RUNNING");

    public static readonly AkuityOrganizationV1ContainerStatus ContainerStatusError = new("CONTAINER_STATUS_ERROR");

    public static readonly AkuityOrganizationV1ContainerStatus ContainerStatusCompleted = new(
        "CONTAINER_STATUS_COMPLETED");

    public static readonly AkuityOrganizationV1ContainerStatus ContainerStatusPending = new("CONTAINER_STATUS_PENDING");

    public TResult Match<TResult>(Func<TResult> onContainerStatusUnspecified,
        Func<TResult> onContainerStatusRunning,
        Func<TResult> onContainerStatusError,
        Func<TResult> onContainerStatusCompleted,
        Func<TResult> onContainerStatusPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContainerStatusUnspecified => onContainerStatusUnspecified(),
            _ when this == ContainerStatusRunning => onContainerStatusRunning(),
            _ when this == ContainerStatusError => onContainerStatusError(),
            _ when this == ContainerStatusCompleted => onContainerStatusCompleted(),
            _ when this == ContainerStatusPending => onContainerStatusPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onContainerStatusUnspecified,
        Action onContainerStatusRunning,
        Action onContainerStatusError,
        Action onContainerStatusCompleted,
        Action onContainerStatusPending,
        Action<string> otherwise)
    {
        if (this == ContainerStatusUnspecified) onContainerStatusUnspecified();
        else if (this == ContainerStatusRunning) onContainerStatusRunning();
        else if (this == ContainerStatusError) onContainerStatusError();
        else if (this == ContainerStatusCompleted) onContainerStatusCompleted();
        else if (this == ContainerStatusPending) onContainerStatusPending();
        else otherwise(Value);
    }
}
