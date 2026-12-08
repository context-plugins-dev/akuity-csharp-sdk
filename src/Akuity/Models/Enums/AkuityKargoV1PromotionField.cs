using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityKargoV1PromotionField>))]
public sealed class AkuityKargoV1PromotionField : OpenStringEnum<AkuityKargoV1PromotionField>
{
    private AkuityKargoV1PromotionField(string value) : base(value)
    {
    }

    public static readonly AkuityKargoV1PromotionField PromotionFieldUnspecified = new("PROMOTION_FIELD_UNSPECIFIED");

    public static readonly AkuityKargoV1PromotionField PromotionFieldStages = new("PROMOTION_FIELD_STAGES");

    public static readonly AkuityKargoV1PromotionField PromotionFieldProjects = new("PROMOTION_FIELD_PROJECTS");

    public static readonly AkuityKargoV1PromotionField PromotionFieldInitiators = new("PROMOTION_FIELD_INITIATORS");

    public static readonly AkuityKargoV1PromotionField PromotionFieldPromotions = new("PROMOTION_FIELD_PROMOTIONS");

    public static readonly AkuityKargoV1PromotionField PromotionFieldInstanceNames = new(
        "PROMOTION_FIELD_INSTANCE_NAMES");

    public TResult Match<TResult>(Func<TResult> onPromotionFieldUnspecified,
        Func<TResult> onPromotionFieldStages,
        Func<TResult> onPromotionFieldProjects,
        Func<TResult> onPromotionFieldInitiators,
        Func<TResult> onPromotionFieldPromotions,
        Func<TResult> onPromotionFieldInstanceNames,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PromotionFieldUnspecified => onPromotionFieldUnspecified(),
            _ when this == PromotionFieldStages => onPromotionFieldStages(),
            _ when this == PromotionFieldProjects => onPromotionFieldProjects(),
            _ when this == PromotionFieldInitiators => onPromotionFieldInitiators(),
            _ when this == PromotionFieldPromotions => onPromotionFieldPromotions(),
            _ when this == PromotionFieldInstanceNames => onPromotionFieldInstanceNames(),
            _ => otherwise(Value)
        };

    public void Match(Action onPromotionFieldUnspecified,
        Action onPromotionFieldStages,
        Action onPromotionFieldProjects,
        Action onPromotionFieldInitiators,
        Action onPromotionFieldPromotions,
        Action onPromotionFieldInstanceNames,
        Action<string> otherwise)
    {
        if (this == PromotionFieldUnspecified) onPromotionFieldUnspecified();
        else if (this == PromotionFieldStages) onPromotionFieldStages();
        else if (this == PromotionFieldProjects) onPromotionFieldProjects();
        else if (this == PromotionFieldInitiators) onPromotionFieldInitiators();
        else if (this == PromotionFieldPromotions) onPromotionFieldPromotions();
        else if (this == PromotionFieldInstanceNames) onPromotionFieldInstanceNames();
        else otherwise(Value);
    }
}
