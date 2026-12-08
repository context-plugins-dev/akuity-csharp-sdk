using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1NotificationDeliveryStatus>))]
public sealed class AkuityOrganizationV1NotificationDeliveryStatus : OpenStringEnum<AkuityOrganizationV1NotificationDeliveryStatus>
{
    private AkuityOrganizationV1NotificationDeliveryStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1NotificationDeliveryStatus NotificationDeliveryStatusUnspecified = new(
        "NOTIFICATION_DELIVERY_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1NotificationDeliveryStatus NotificationDeliveryStatusSuccess = new(
        "NOTIFICATION_DELIVERY_STATUS_SUCCESS");

    public static readonly AkuityOrganizationV1NotificationDeliveryStatus NotificationDeliveryStatusFailure = new(
        "NOTIFICATION_DELIVERY_STATUS_FAILURE");

    public TResult Match<TResult>(Func<TResult> onNotificationDeliveryStatusUnspecified,
        Func<TResult> onNotificationDeliveryStatusSuccess,
        Func<TResult> onNotificationDeliveryStatusFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotificationDeliveryStatusUnspecified => onNotificationDeliveryStatusUnspecified(),
            _ when this == NotificationDeliveryStatusSuccess => onNotificationDeliveryStatusSuccess(),
            _ when this == NotificationDeliveryStatusFailure => onNotificationDeliveryStatusFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotificationDeliveryStatusUnspecified,
        Action onNotificationDeliveryStatusSuccess,
        Action onNotificationDeliveryStatusFailure,
        Action<string> otherwise)
    {
        if (this == NotificationDeliveryStatusUnspecified) onNotificationDeliveryStatusUnspecified();
        else if (this == NotificationDeliveryStatusSuccess) onNotificationDeliveryStatusSuccess();
        else if (this == NotificationDeliveryStatusFailure) onNotificationDeliveryStatusFailure();
        else otherwise(Value);
    }
}
