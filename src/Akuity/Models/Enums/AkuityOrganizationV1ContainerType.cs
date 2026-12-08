using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1ContainerType>))]
public sealed class AkuityOrganizationV1ContainerType : OpenStringEnum<AkuityOrganizationV1ContainerType>
{
    private AkuityOrganizationV1ContainerType(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1ContainerType ContainerTypeUnspecified = new(
        "CONTAINER_TYPE_UNSPECIFIED");

    public static readonly AkuityOrganizationV1ContainerType ContainerTypeContainer = new("CONTAINER_TYPE_CONTAINER");

    public static readonly AkuityOrganizationV1ContainerType ContainerTypeInitContainer = new(
        "CONTAINER_TYPE_INIT_CONTAINER");

    public static readonly AkuityOrganizationV1ContainerType ContainerTypeSidecarContainer = new(
        "CONTAINER_TYPE_SIDECAR_CONTAINER");

    public static readonly AkuityOrganizationV1ContainerType ContainerTypeEphemeralContainer = new(
        "CONTAINER_TYPE_EPHEMERAL_CONTAINER");

    public TResult Match<TResult>(Func<TResult> onContainerTypeUnspecified,
        Func<TResult> onContainerTypeContainer,
        Func<TResult> onContainerTypeInitContainer,
        Func<TResult> onContainerTypeSidecarContainer,
        Func<TResult> onContainerTypeEphemeralContainer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ContainerTypeUnspecified => onContainerTypeUnspecified(),
            _ when this == ContainerTypeContainer => onContainerTypeContainer(),
            _ when this == ContainerTypeInitContainer => onContainerTypeInitContainer(),
            _ when this == ContainerTypeSidecarContainer => onContainerTypeSidecarContainer(),
            _ when this == ContainerTypeEphemeralContainer => onContainerTypeEphemeralContainer(),
            _ => otherwise(Value)
        };

    public void Match(Action onContainerTypeUnspecified,
        Action onContainerTypeContainer,
        Action onContainerTypeInitContainer,
        Action onContainerTypeSidecarContainer,
        Action onContainerTypeEphemeralContainer,
        Action<string> otherwise)
    {
        if (this == ContainerTypeUnspecified) onContainerTypeUnspecified();
        else if (this == ContainerTypeContainer) onContainerTypeContainer();
        else if (this == ContainerTypeInitContainer) onContainerTypeInitContainer();
        else if (this == ContainerTypeSidecarContainer) onContainerTypeSidecarContainer();
        else if (this == ContainerTypeEphemeralContainer) onContainerTypeEphemeralContainer();
        else otherwise(Value);
    }
}
