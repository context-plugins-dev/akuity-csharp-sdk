using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1ClusterCommandFor>))]
public sealed class AkuityArgocdV1ClusterCommandFor : OpenStringEnum<AkuityArgocdV1ClusterCommandFor>
{
    private AkuityArgocdV1ClusterCommandFor(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1ClusterCommandFor ClusterCommandForUnspecified = new(
        "CLUSTER_COMMAND_FOR_UNSPECIFIED");

    public static readonly AkuityArgocdV1ClusterCommandFor ClusterCommandForKubectl = new(
        "CLUSTER_COMMAND_FOR_KUBECTL");

    public static readonly AkuityArgocdV1ClusterCommandFor ClusterCommandForEks = new("CLUSTER_COMMAND_FOR_EKS");

    public static readonly AkuityArgocdV1ClusterCommandFor ClusterCommandForAkuityCli = new(
        "CLUSTER_COMMAND_FOR_AKUITY_CLI");

    public TResult Match<TResult>(Func<TResult> onClusterCommandForUnspecified,
        Func<TResult> onClusterCommandForKubectl,
        Func<TResult> onClusterCommandForEks,
        Func<TResult> onClusterCommandForAkuityCli,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClusterCommandForUnspecified => onClusterCommandForUnspecified(),
            _ when this == ClusterCommandForKubectl => onClusterCommandForKubectl(),
            _ when this == ClusterCommandForEks => onClusterCommandForEks(),
            _ when this == ClusterCommandForAkuityCli => onClusterCommandForAkuityCli(),
            _ => otherwise(Value)
        };

    public void Match(Action onClusterCommandForUnspecified,
        Action onClusterCommandForKubectl,
        Action onClusterCommandForEks,
        Action onClusterCommandForAkuityCli,
        Action<string> otherwise)
    {
        if (this == ClusterCommandForUnspecified) onClusterCommandForUnspecified();
        else if (this == ClusterCommandForKubectl) onClusterCommandForKubectl();
        else if (this == ClusterCommandForEks) onClusterCommandForEks();
        else if (this == ClusterCommandForAkuityCli) onClusterCommandForAkuityCli();
        else otherwise(Value);
    }
}
