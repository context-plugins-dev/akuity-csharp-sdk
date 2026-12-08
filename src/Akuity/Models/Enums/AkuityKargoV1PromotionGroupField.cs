using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityKargoV1PromotionGroupField>))]
public sealed class AkuityKargoV1PromotionGroupField : OpenStringEnum<AkuityKargoV1PromotionGroupField>
{
    private AkuityKargoV1PromotionGroupField(string value) : base(value)
    {
    }

    public static readonly AkuityKargoV1PromotionGroupField PromotionGroupFieldUnspecified = new(
        "PROMOTION_GROUP_FIELD_UNSPECIFIED");

    public static readonly AkuityKargoV1PromotionGroupField PromotionGroupFieldStages = new(
        "PROMOTION_GROUP_FIELD_STAGES");

    public static readonly AkuityKargoV1PromotionGroupField PromotionGroupFieldProjects = new(
        "PROMOTION_GROUP_FIELD_PROJECTS");

    public static readonly AkuityKargoV1PromotionGroupField PromotionGroupFieldInitiators = new(
        "PROMOTION_GROUP_FIELD_INITIATORS");

    public static readonly AkuityKargoV1PromotionGroupField PromotionGroupFieldInstanceNames = new(
        "PROMOTION_GROUP_FIELD_INSTANCE_NAMES");

    public static readonly AkuityKargoV1PromotionGroupField PromotionGroupFieldStatus = new(
        "PROMOTION_GROUP_FIELD_STATUS");

    public TResult Match<TResult>(Func<TResult> onPromotionGroupFieldUnspecified,
        Func<TResult> onPromotionGroupFieldStages,
        Func<TResult> onPromotionGroupFieldProjects,
        Func<TResult> onPromotionGroupFieldInitiators,
        Func<TResult> onPromotionGroupFieldInstanceNames,
        Func<TResult> onPromotionGroupFieldStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PromotionGroupFieldUnspecified => onPromotionGroupFieldUnspecified(),
            _ when this == PromotionGroupFieldStages => onPromotionGroupFieldStages(),
            _ when this == PromotionGroupFieldProjects => onPromotionGroupFieldProjects(),
            _ when this == PromotionGroupFieldInitiators => onPromotionGroupFieldInitiators(),
            _ when this == PromotionGroupFieldInstanceNames => onPromotionGroupFieldInstanceNames(),
            _ when this == PromotionGroupFieldStatus => onPromotionGroupFieldStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onPromotionGroupFieldUnspecified,
        Action onPromotionGroupFieldStages,
        Action onPromotionGroupFieldProjects,
        Action onPromotionGroupFieldInitiators,
        Action onPromotionGroupFieldInstanceNames,
        Action onPromotionGroupFieldStatus,
        Action<string> otherwise)
    {
        if (this == PromotionGroupFieldUnspecified) onPromotionGroupFieldUnspecified();
        else if (this == PromotionGroupFieldStages) onPromotionGroupFieldStages();
        else if (this == PromotionGroupFieldProjects) onPromotionGroupFieldProjects();
        else if (this == PromotionGroupFieldInitiators) onPromotionGroupFieldInitiators();
        else if (this == PromotionGroupFieldInstanceNames) onPromotionGroupFieldInstanceNames();
        else if (this == PromotionGroupFieldStatus) onPromotionGroupFieldStatus();
        else otherwise(Value);
    }
}
