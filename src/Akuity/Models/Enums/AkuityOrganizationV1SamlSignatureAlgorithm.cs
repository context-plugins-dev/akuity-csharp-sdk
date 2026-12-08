using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1SamlSignatureAlgorithm>))]
public sealed class AkuityOrganizationV1SamlSignatureAlgorithm : OpenStringEnum<AkuityOrganizationV1SamlSignatureAlgorithm>
{
    private AkuityOrganizationV1SamlSignatureAlgorithm(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1SamlSignatureAlgorithm SamlSignatureAlgorithmUnspecified = new(
        "SAML_SIGNATURE_ALGORITHM_UNSPECIFIED");

    public static readonly AkuityOrganizationV1SamlSignatureAlgorithm SamlSignatureAlgorithmRsaSha256 = new(
        "SAML_SIGNATURE_ALGORITHM_RSA_SHA256");

    public static readonly AkuityOrganizationV1SamlSignatureAlgorithm SamlSignatureAlgorithmRsaSha1 = new(
        "SAML_SIGNATURE_ALGORITHM_RSA_SHA1");

    public TResult Match<TResult>(Func<TResult> onSamlSignatureAlgorithmUnspecified,
        Func<TResult> onSamlSignatureAlgorithmRsaSha256,
        Func<TResult> onSamlSignatureAlgorithmRsaSha1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SamlSignatureAlgorithmUnspecified => onSamlSignatureAlgorithmUnspecified(),
            _ when this == SamlSignatureAlgorithmRsaSha256 => onSamlSignatureAlgorithmRsaSha256(),
            _ when this == SamlSignatureAlgorithmRsaSha1 => onSamlSignatureAlgorithmRsaSha1(),
            _ => otherwise(Value)
        };

    public void Match(Action onSamlSignatureAlgorithmUnspecified,
        Action onSamlSignatureAlgorithmRsaSha256,
        Action onSamlSignatureAlgorithmRsaSha1,
        Action<string> otherwise)
    {
        if (this == SamlSignatureAlgorithmUnspecified) onSamlSignatureAlgorithmUnspecified();
        else if (this == SamlSignatureAlgorithmRsaSha256) onSamlSignatureAlgorithmRsaSha256();
        else if (this == SamlSignatureAlgorithmRsaSha1) onSamlSignatureAlgorithmRsaSha1();
        else otherwise(Value);
    }
}
