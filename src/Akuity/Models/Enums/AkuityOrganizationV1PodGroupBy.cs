using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1PodGroupBy>))]
public sealed class AkuityOrganizationV1PodGroupBy : OpenStringEnum<AkuityOrganizationV1PodGroupBy>
{
    private AkuityOrganizationV1PodGroupBy(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1PodGroupBy PodGroupByUnspecified = new("POD_GROUP_BY_UNSPECIFIED");

    public static readonly AkuityOrganizationV1PodGroupBy PodGroupByCluster = new("POD_GROUP_BY_CLUSTER");

    public static readonly AkuityOrganizationV1PodGroupBy PodGroupByAvailabilityZone = new(
        "POD_GROUP_BY_AVAILABILITY_ZONE");

    public static readonly AkuityOrganizationV1PodGroupBy PodGroupByRegion = new("POD_GROUP_BY_REGION");

    public static readonly AkuityOrganizationV1PodGroupBy PodGroupByNode = new("POD_GROUP_BY_NODE");

    public TResult Match<TResult>(Func<TResult> onPodGroupByUnspecified,
        Func<TResult> onPodGroupByCluster,
        Func<TResult> onPodGroupByAvailabilityZone,
        Func<TResult> onPodGroupByRegion,
        Func<TResult> onPodGroupByNode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PodGroupByUnspecified => onPodGroupByUnspecified(),
            _ when this == PodGroupByCluster => onPodGroupByCluster(),
            _ when this == PodGroupByAvailabilityZone => onPodGroupByAvailabilityZone(),
            _ when this == PodGroupByRegion => onPodGroupByRegion(),
            _ when this == PodGroupByNode => onPodGroupByNode(),
            _ => otherwise(Value)
        };

    public void Match(Action onPodGroupByUnspecified,
        Action onPodGroupByCluster,
        Action onPodGroupByAvailabilityZone,
        Action onPodGroupByRegion,
        Action onPodGroupByNode,
        Action<string> otherwise)
    {
        if (this == PodGroupByUnspecified) onPodGroupByUnspecified();
        else if (this == PodGroupByCluster) onPodGroupByCluster();
        else if (this == PodGroupByAvailabilityZone) onPodGroupByAvailabilityZone();
        else if (this == PodGroupByRegion) onPodGroupByRegion();
        else if (this == PodGroupByNode) onPodGroupByNode();
        else otherwise(Value);
    }
}
