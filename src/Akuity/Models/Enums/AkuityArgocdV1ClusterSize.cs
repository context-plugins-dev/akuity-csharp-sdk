using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1ClusterSize>))]
public sealed class AkuityArgocdV1ClusterSize : OpenStringEnum<AkuityArgocdV1ClusterSize>
{
    private AkuityArgocdV1ClusterSize(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1ClusterSize ClusterSizeUnspecified = new("CLUSTER_SIZE_UNSPECIFIED");

    public static readonly AkuityArgocdV1ClusterSize ClusterSizeSmall = new("CLUSTER_SIZE_SMALL");

    public static readonly AkuityArgocdV1ClusterSize ClusterSizeMedium = new("CLUSTER_SIZE_MEDIUM");

    public static readonly AkuityArgocdV1ClusterSize ClusterSizeLarge = new("CLUSTER_SIZE_LARGE");

    public static readonly AkuityArgocdV1ClusterSize ClusterSizeAuto = new("CLUSTER_SIZE_AUTO");

    public TResult Match<TResult>(Func<TResult> onClusterSizeUnspecified,
        Func<TResult> onClusterSizeSmall,
        Func<TResult> onClusterSizeMedium,
        Func<TResult> onClusterSizeLarge,
        Func<TResult> onClusterSizeAuto,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClusterSizeUnspecified => onClusterSizeUnspecified(),
            _ when this == ClusterSizeSmall => onClusterSizeSmall(),
            _ when this == ClusterSizeMedium => onClusterSizeMedium(),
            _ when this == ClusterSizeLarge => onClusterSizeLarge(),
            _ when this == ClusterSizeAuto => onClusterSizeAuto(),
            _ => otherwise(Value)
        };

    public void Match(Action onClusterSizeUnspecified,
        Action onClusterSizeSmall,
        Action onClusterSizeMedium,
        Action onClusterSizeLarge,
        Action onClusterSizeAuto,
        Action<string> otherwise)
    {
        if (this == ClusterSizeUnspecified) onClusterSizeUnspecified();
        else if (this == ClusterSizeSmall) onClusterSizeSmall();
        else if (this == ClusterSizeMedium) onClusterSizeMedium();
        else if (this == ClusterSizeLarge) onClusterSizeLarge();
        else if (this == ClusterSizeAuto) onClusterSizeAuto();
        else otherwise(Value);
    }
}
