using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1OnConflictAction>))]
public sealed class AkuityArgocdV1OnConflictAction : OpenStringEnum<AkuityArgocdV1OnConflictAction>
{
    private AkuityArgocdV1OnConflictAction(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1OnConflictAction OnConflictActionUnspecified = new(
        "ON_CONFLICT_ACTION_UNSPECIFIED");

    public static readonly AkuityArgocdV1OnConflictAction OnConflictActionSkip = new("ON_CONFLICT_ACTION_SKIP");

    public static readonly AkuityArgocdV1OnConflictAction OnConflictActionOverwrite = new(
        "ON_CONFLICT_ACTION_OVERWRITE");

    public TResult Match<TResult>(Func<TResult> onOnConflictActionUnspecified,
        Func<TResult> onOnConflictActionSkip,
        Func<TResult> onOnConflictActionOverwrite,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnConflictActionUnspecified => onOnConflictActionUnspecified(),
            _ when this == OnConflictActionSkip => onOnConflictActionSkip(),
            _ when this == OnConflictActionOverwrite => onOnConflictActionOverwrite(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnConflictActionUnspecified,
        Action onOnConflictActionSkip,
        Action onOnConflictActionOverwrite,
        Action<string> otherwise)
    {
        if (this == OnConflictActionUnspecified) onOnConflictActionUnspecified();
        else if (this == OnConflictActionSkip) onOnConflictActionSkip();
        else if (this == OnConflictActionOverwrite) onOnConflictActionOverwrite();
        else otherwise(Value);
    }
}
