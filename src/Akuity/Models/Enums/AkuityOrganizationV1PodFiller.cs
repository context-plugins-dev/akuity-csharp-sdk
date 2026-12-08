using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1PodFiller>))]
public sealed class AkuityOrganizationV1PodFiller : OpenStringEnum<AkuityOrganizationV1PodFiller>
{
    private AkuityOrganizationV1PodFiller(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1PodFiller PodFillerUnspecified = new("POD_FILLER_UNSPECIFIED");

    public static readonly AkuityOrganizationV1PodFiller PodFillerUsageCpu = new("POD_FILLER_USAGE_CPU");

    public static readonly AkuityOrganizationV1PodFiller PodFillerUsageMemory = new("POD_FILLER_USAGE_MEMORY");

    public static readonly AkuityOrganizationV1PodFiller PodFillerStatus = new("POD_FILLER_STATUS");

    public TResult Match<TResult>(Func<TResult> onPodFillerUnspecified,
        Func<TResult> onPodFillerUsageCpu,
        Func<TResult> onPodFillerUsageMemory,
        Func<TResult> onPodFillerStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PodFillerUnspecified => onPodFillerUnspecified(),
            _ when this == PodFillerUsageCpu => onPodFillerUsageCpu(),
            _ when this == PodFillerUsageMemory => onPodFillerUsageMemory(),
            _ when this == PodFillerStatus => onPodFillerStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onPodFillerUnspecified,
        Action onPodFillerUsageCpu,
        Action onPodFillerUsageMemory,
        Action onPodFillerStatus,
        Action<string> otherwise)
    {
        if (this == PodFillerUnspecified) onPodFillerUnspecified();
        else if (this == PodFillerUsageCpu) onPodFillerUsageCpu();
        else if (this == PodFillerUsageMemory) onPodFillerUsageMemory();
        else if (this == PodFillerStatus) onPodFillerStatus();
        else otherwise(Value);
    }
}
