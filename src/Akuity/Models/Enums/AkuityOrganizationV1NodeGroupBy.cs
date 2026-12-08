using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1NodeGroupBy>))]
public sealed class AkuityOrganizationV1NodeGroupBy : OpenStringEnum<AkuityOrganizationV1NodeGroupBy>
{
    private AkuityOrganizationV1NodeGroupBy(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1NodeGroupBy NodeGroupByUnspecified = new("NODE_GROUP_BY_UNSPECIFIED");

    public static readonly AkuityOrganizationV1NodeGroupBy NodeGroupByCluster = new("NODE_GROUP_BY_CLUSTER");

    public static readonly AkuityOrganizationV1NodeGroupBy NodeGroupByAvailabilityZone = new(
        "NODE_GROUP_BY_AVAILABILITY_ZONE");

    public static readonly AkuityOrganizationV1NodeGroupBy NodeGroupByRegion = new("NODE_GROUP_BY_REGION");

    public static readonly AkuityOrganizationV1NodeGroupBy NodeGroupByHostname = new("NODE_GROUP_BY_HOSTNAME");

    public TResult Match<TResult>(Func<TResult> onNodeGroupByUnspecified,
        Func<TResult> onNodeGroupByCluster,
        Func<TResult> onNodeGroupByAvailabilityZone,
        Func<TResult> onNodeGroupByRegion,
        Func<TResult> onNodeGroupByHostname,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NodeGroupByUnspecified => onNodeGroupByUnspecified(),
            _ when this == NodeGroupByCluster => onNodeGroupByCluster(),
            _ when this == NodeGroupByAvailabilityZone => onNodeGroupByAvailabilityZone(),
            _ when this == NodeGroupByRegion => onNodeGroupByRegion(),
            _ when this == NodeGroupByHostname => onNodeGroupByHostname(),
            _ => otherwise(Value)
        };

    public void Match(Action onNodeGroupByUnspecified,
        Action onNodeGroupByCluster,
        Action onNodeGroupByAvailabilityZone,
        Action onNodeGroupByRegion,
        Action onNodeGroupByHostname,
        Action<string> otherwise)
    {
        if (this == NodeGroupByUnspecified) onNodeGroupByUnspecified();
        else if (this == NodeGroupByCluster) onNodeGroupByCluster();
        else if (this == NodeGroupByAvailabilityZone) onNodeGroupByAvailabilityZone();
        else if (this == NodeGroupByRegion) onNodeGroupByRegion();
        else if (this == NodeGroupByHostname) onNodeGroupByHostname();
        else otherwise(Value);
    }
}
