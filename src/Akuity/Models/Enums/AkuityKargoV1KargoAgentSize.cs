using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityKargoV1KargoAgentSize>))]
public sealed class AkuityKargoV1KargoAgentSize : OpenStringEnum<AkuityKargoV1KargoAgentSize>
{
    private AkuityKargoV1KargoAgentSize(string value) : base(value)
    {
    }

    public static readonly AkuityKargoV1KargoAgentSize KargoAgentSizeUnspecified = new("KARGO_AGENT_SIZE_UNSPECIFIED");

    public static readonly AkuityKargoV1KargoAgentSize KargoAgentSizeSmall = new("KARGO_AGENT_SIZE_SMALL");

    public static readonly AkuityKargoV1KargoAgentSize KargoAgentSizeMedium = new("KARGO_AGENT_SIZE_MEDIUM");

    public static readonly AkuityKargoV1KargoAgentSize KargoAgentSizeLarge = new("KARGO_AGENT_SIZE_LARGE");

    public TResult Match<TResult>(Func<TResult> onKargoAgentSizeUnspecified,
        Func<TResult> onKargoAgentSizeSmall,
        Func<TResult> onKargoAgentSizeMedium,
        Func<TResult> onKargoAgentSizeLarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == KargoAgentSizeUnspecified => onKargoAgentSizeUnspecified(),
            _ when this == KargoAgentSizeSmall => onKargoAgentSizeSmall(),
            _ when this == KargoAgentSizeMedium => onKargoAgentSizeMedium(),
            _ when this == KargoAgentSizeLarge => onKargoAgentSizeLarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onKargoAgentSizeUnspecified,
        Action onKargoAgentSizeSmall,
        Action onKargoAgentSizeMedium,
        Action onKargoAgentSizeLarge,
        Action<string> otherwise)
    {
        if (this == KargoAgentSizeUnspecified) onKargoAgentSizeUnspecified();
        else if (this == KargoAgentSizeSmall) onKargoAgentSizeSmall();
        else if (this == KargoAgentSizeMedium) onKargoAgentSizeMedium();
        else if (this == KargoAgentSizeLarge) onKargoAgentSizeLarge();
        else otherwise(Value);
    }
}
