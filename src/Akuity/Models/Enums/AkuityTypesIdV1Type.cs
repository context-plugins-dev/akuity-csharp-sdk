using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesIdV1Type>))]
public sealed class AkuityTypesIdV1Type : OpenStringEnum<AkuityTypesIdV1Type>
{
    private AkuityTypesIdV1Type(string value) : base(value)
    {
    }

    public static readonly AkuityTypesIdV1Type Unspecified = new("UNSPECIFIED");

    public static readonly AkuityTypesIdV1Type Id = new("ID");

    public static readonly AkuityTypesIdV1Type Name = new("NAME");

    public TResult Match<TResult>(Func<TResult> onUnspecified,
        Func<TResult> onId,
        Func<TResult> onName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unspecified => onUnspecified(),
            _ when this == Id => onId(),
            _ when this == Name => onName(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnspecified, Action onId, Action onName, Action<string> otherwise)
    {
        if (this == Unspecified) onUnspecified();
        else if (this == Id) onId();
        else if (this == Name) onName();
        else otherwise(Value);
    }
}
