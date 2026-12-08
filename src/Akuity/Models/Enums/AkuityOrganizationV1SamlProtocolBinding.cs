using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1SamlProtocolBinding>))]
public sealed class AkuityOrganizationV1SamlProtocolBinding : OpenStringEnum<AkuityOrganizationV1SamlProtocolBinding>
{
    private AkuityOrganizationV1SamlProtocolBinding(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1SamlProtocolBinding SamlProtocolBindingUnspecified = new(
        "SAML_PROTOCOL_BINDING_UNSPECIFIED");

    public static readonly AkuityOrganizationV1SamlProtocolBinding SamlProtocolBindingHttpRedirect = new(
        "SAML_PROTOCOL_BINDING_HTTP_REDIRECT");

    public static readonly AkuityOrganizationV1SamlProtocolBinding SamlProtocolBindingHttpPost = new(
        "SAML_PROTOCOL_BINDING_HTTP_POST");

    public TResult Match<TResult>(Func<TResult> onSamlProtocolBindingUnspecified,
        Func<TResult> onSamlProtocolBindingHttpRedirect,
        Func<TResult> onSamlProtocolBindingHttpPost,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SamlProtocolBindingUnspecified => onSamlProtocolBindingUnspecified(),
            _ when this == SamlProtocolBindingHttpRedirect => onSamlProtocolBindingHttpRedirect(),
            _ when this == SamlProtocolBindingHttpPost => onSamlProtocolBindingHttpPost(),
            _ => otherwise(Value)
        };

    public void Match(Action onSamlProtocolBindingUnspecified,
        Action onSamlProtocolBindingHttpRedirect,
        Action onSamlProtocolBindingHttpPost,
        Action<string> otherwise)
    {
        if (this == SamlProtocolBindingUnspecified) onSamlProtocolBindingUnspecified();
        else if (this == SamlProtocolBindingHttpRedirect) onSamlProtocolBindingHttpRedirect();
        else if (this == SamlProtocolBindingHttpPost) onSamlProtocolBindingHttpPost();
        else otherwise(Value);
    }
}
