using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1ApplicationGroupBy>))]
public sealed class AkuityOrganizationV1ApplicationGroupBy : OpenStringEnum<AkuityOrganizationV1ApplicationGroupBy>
{
    private AkuityOrganizationV1ApplicationGroupBy(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1ApplicationGroupBy ApplicationGroupByUnspecified = new(
        "APPLICATION_GROUP_BY_UNSPECIFIED");

    public static readonly AkuityOrganizationV1ApplicationGroupBy ApplicationGroupByCluster = new(
        "APPLICATION_GROUP_BY_CLUSTER");

    public TResult Match<TResult>(Func<TResult> onApplicationGroupByUnspecified,
        Func<TResult> onApplicationGroupByCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationGroupByUnspecified => onApplicationGroupByUnspecified(),
            _ when this == ApplicationGroupByCluster => onApplicationGroupByCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationGroupByUnspecified,
        Action onApplicationGroupByCluster,
        Action<string> otherwise)
    {
        if (this == ApplicationGroupByUnspecified) onApplicationGroupByUnspecified();
        else if (this == ApplicationGroupByCluster) onApplicationGroupByCluster();
        else otherwise(Value);
    }
}
