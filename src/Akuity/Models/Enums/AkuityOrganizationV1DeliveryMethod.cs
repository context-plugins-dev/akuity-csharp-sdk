using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1DeliveryMethod>))]
public sealed class AkuityOrganizationV1DeliveryMethod : OpenStringEnum<AkuityOrganizationV1DeliveryMethod>
{
    private AkuityOrganizationV1DeliveryMethod(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1DeliveryMethod DeliveryMethodUnspecified = new(
        "DELIVERY_METHOD_UNSPECIFIED");

    public static readonly AkuityOrganizationV1DeliveryMethod DeliveryMethodWebhook = new("DELIVERY_METHOD_WEBHOOK");

    public static readonly AkuityOrganizationV1DeliveryMethod DeliveryMethodEmail = new("DELIVERY_METHOD_EMAIL");

    public TResult Match<TResult>(Func<TResult> onDeliveryMethodUnspecified,
        Func<TResult> onDeliveryMethodWebhook,
        Func<TResult> onDeliveryMethodEmail,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeliveryMethodUnspecified => onDeliveryMethodUnspecified(),
            _ when this == DeliveryMethodWebhook => onDeliveryMethodWebhook(),
            _ when this == DeliveryMethodEmail => onDeliveryMethodEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeliveryMethodUnspecified,
        Action onDeliveryMethodWebhook,
        Action onDeliveryMethodEmail,
        Action<string> otherwise)
    {
        if (this == DeliveryMethodUnspecified) onDeliveryMethodUnspecified();
        else if (this == DeliveryMethodWebhook) onDeliveryMethodWebhook();
        else if (this == DeliveryMethodEmail) onDeliveryMethodEmail();
        else otherwise(Value);
    }
}
