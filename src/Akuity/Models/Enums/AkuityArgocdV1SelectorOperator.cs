using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1SelectorOperator>))]
public sealed class AkuityArgocdV1SelectorOperator : OpenStringEnum<AkuityArgocdV1SelectorOperator>
{
    private AkuityArgocdV1SelectorOperator(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1SelectorOperator SelectorOperatorUnspecified = new(
        "SELECTOR_OPERATOR_UNSPECIFIED");

    public static readonly AkuityArgocdV1SelectorOperator SelectorOperatorIn = new("SELECTOR_OPERATOR_IN");

    public static readonly AkuityArgocdV1SelectorOperator SelectorOperatorNotIn = new("SELECTOR_OPERATOR_NOT_IN");

    public TResult Match<TResult>(Func<TResult> onSelectorOperatorUnspecified,
        Func<TResult> onSelectorOperatorIn,
        Func<TResult> onSelectorOperatorNotIn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SelectorOperatorUnspecified => onSelectorOperatorUnspecified(),
            _ when this == SelectorOperatorIn => onSelectorOperatorIn(),
            _ when this == SelectorOperatorNotIn => onSelectorOperatorNotIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelectorOperatorUnspecified,
        Action onSelectorOperatorIn,
        Action onSelectorOperatorNotIn,
        Action<string> otherwise)
    {
        if (this == SelectorOperatorUnspecified) onSelectorOperatorUnspecified();
        else if (this == SelectorOperatorIn) onSelectorOperatorIn();
        else if (this == SelectorOperatorNotIn) onSelectorOperatorNotIn();
        else otherwise(Value);
    }
}
