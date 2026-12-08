using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1NodeFiller>))]
public sealed class AkuityOrganizationV1NodeFiller : OpenStringEnum<AkuityOrganizationV1NodeFiller>
{
    private AkuityOrganizationV1NodeFiller(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1NodeFiller NodeFillerUnspecified = new("NODE_FILLER_UNSPECIFIED");

    public static readonly AkuityOrganizationV1NodeFiller NodeFillerUsageCpu = new("NODE_FILLER_USAGE_CPU");

    public static readonly AkuityOrganizationV1NodeFiller NodeFillerUsageMemory = new("NODE_FILLER_USAGE_MEMORY");

    public static readonly AkuityOrganizationV1NodeFiller NodeFillerAllocatedPods = new("NODE_FILLER_ALLOCATED_PODS");

    public static readonly AkuityOrganizationV1NodeFiller NodeFillerUsagePods = new("NODE_FILLER_USAGE_PODS");

    public TResult Match<TResult>(Func<TResult> onNodeFillerUnspecified,
        Func<TResult> onNodeFillerUsageCpu,
        Func<TResult> onNodeFillerUsageMemory,
        Func<TResult> onNodeFillerAllocatedPods,
        Func<TResult> onNodeFillerUsagePods,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NodeFillerUnspecified => onNodeFillerUnspecified(),
            _ when this == NodeFillerUsageCpu => onNodeFillerUsageCpu(),
            _ when this == NodeFillerUsageMemory => onNodeFillerUsageMemory(),
            _ when this == NodeFillerAllocatedPods => onNodeFillerAllocatedPods(),
            _ when this == NodeFillerUsagePods => onNodeFillerUsagePods(),
            _ => otherwise(Value)
        };

    public void Match(Action onNodeFillerUnspecified,
        Action onNodeFillerUsageCpu,
        Action onNodeFillerUsageMemory,
        Action onNodeFillerAllocatedPods,
        Action onNodeFillerUsagePods,
        Action<string> otherwise)
    {
        if (this == NodeFillerUnspecified) onNodeFillerUnspecified();
        else if (this == NodeFillerUsageCpu) onNodeFillerUsageCpu();
        else if (this == NodeFillerUsageMemory) onNodeFillerUsageMemory();
        else if (this == NodeFillerAllocatedPods) onNodeFillerAllocatedPods();
        else if (this == NodeFillerUsagePods) onNodeFillerUsagePods();
        else otherwise(Value);
    }
}
