using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1DirectClusterType>))]
public sealed class AkuityArgocdV1DirectClusterType : OpenStringEnum<AkuityArgocdV1DirectClusterType>
{
    private AkuityArgocdV1DirectClusterType(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1DirectClusterType DirectClusterTypeUpbound = new(
        "DIRECT_CLUSTER_TYPE_UPBOUND");

    public static readonly AkuityArgocdV1DirectClusterType DirectClusterTypeKargo = new("DIRECT_CLUSTER_TYPE_KARGO");

    public TResult Match<TResult>(Func<TResult> onDirectClusterTypeUpbound,
        Func<TResult> onDirectClusterTypeKargo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DirectClusterTypeUpbound => onDirectClusterTypeUpbound(),
            _ when this == DirectClusterTypeKargo => onDirectClusterTypeKargo(),
            _ => otherwise(Value)
        };

    public void Match(Action onDirectClusterTypeUpbound, Action onDirectClusterTypeKargo, Action<string> otherwise)
    {
        if (this == DirectClusterTypeUpbound) onDirectClusterTypeUpbound();
        else if (this == DirectClusterTypeKargo) onDirectClusterTypeKargo();
        else otherwise(Value);
    }
}
