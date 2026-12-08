using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1SamlDigestAlgorithm>))]
public sealed class AkuityOrganizationV1SamlDigestAlgorithm : OpenStringEnum<AkuityOrganizationV1SamlDigestAlgorithm>
{
    private AkuityOrganizationV1SamlDigestAlgorithm(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1SamlDigestAlgorithm SamlDigestAlgorithmUnspecified = new(
        "SAML_DIGEST_ALGORITHM_UNSPECIFIED");

    public static readonly AkuityOrganizationV1SamlDigestAlgorithm SamlDigestAlgorithmSha256 = new(
        "SAML_DIGEST_ALGORITHM_SHA256");

    public static readonly AkuityOrganizationV1SamlDigestAlgorithm SamlDigestAlgorithmSha1 = new(
        "SAML_DIGEST_ALGORITHM_SHA1");

    public TResult Match<TResult>(Func<TResult> onSamlDigestAlgorithmUnspecified,
        Func<TResult> onSamlDigestAlgorithmSha256,
        Func<TResult> onSamlDigestAlgorithmSha1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SamlDigestAlgorithmUnspecified => onSamlDigestAlgorithmUnspecified(),
            _ when this == SamlDigestAlgorithmSha256 => onSamlDigestAlgorithmSha256(),
            _ when this == SamlDigestAlgorithmSha1 => onSamlDigestAlgorithmSha1(),
            _ => otherwise(Value)
        };

    public void Match(Action onSamlDigestAlgorithmUnspecified,
        Action onSamlDigestAlgorithmSha256,
        Action onSamlDigestAlgorithmSha1,
        Action<string> otherwise)
    {
        if (this == SamlDigestAlgorithmUnspecified) onSamlDigestAlgorithmUnspecified();
        else if (this == SamlDigestAlgorithmSha256) onSamlDigestAlgorithmSha256();
        else if (this == SamlDigestAlgorithmSha1) onSamlDigestAlgorithmSha1();
        else otherwise(Value);
    }
}
