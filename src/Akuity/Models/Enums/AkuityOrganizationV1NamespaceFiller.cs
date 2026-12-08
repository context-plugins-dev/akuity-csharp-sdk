using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1NamespaceFiller>))]
public sealed class AkuityOrganizationV1NamespaceFiller : OpenStringEnum<AkuityOrganizationV1NamespaceFiller>
{
    private AkuityOrganizationV1NamespaceFiller(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1NamespaceFiller NamespaceFillerUnspecified = new(
        "NAMESPACE_FILLER_UNSPECIFIED");

    public static readonly AkuityOrganizationV1NamespaceFiller NamespaceFillerUsageCpu = new(
        "NAMESPACE_FILLER_USAGE_CPU");

    public static readonly AkuityOrganizationV1NamespaceFiller NamespaceFillerUsageMemory = new(
        "NAMESPACE_FILLER_USAGE_MEMORY");

    public static readonly AkuityOrganizationV1NamespaceFiller NamespaceFillerUsageToRequestCpu = new(
        "NAMESPACE_FILLER_USAGE_TO_REQUEST_CPU");

    public static readonly AkuityOrganizationV1NamespaceFiller NamespaceFillerUsageToRequestMemory = new(
        "NAMESPACE_FILLER_USAGE_TO_REQUEST_MEMORY");

    public TResult Match<TResult>(Func<TResult> onNamespaceFillerUnspecified,
        Func<TResult> onNamespaceFillerUsageCpu,
        Func<TResult> onNamespaceFillerUsageMemory,
        Func<TResult> onNamespaceFillerUsageToRequestCpu,
        Func<TResult> onNamespaceFillerUsageToRequestMemory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NamespaceFillerUnspecified => onNamespaceFillerUnspecified(),
            _ when this == NamespaceFillerUsageCpu => onNamespaceFillerUsageCpu(),
            _ when this == NamespaceFillerUsageMemory => onNamespaceFillerUsageMemory(),
            _ when this == NamespaceFillerUsageToRequestCpu => onNamespaceFillerUsageToRequestCpu(),
            _ when this == NamespaceFillerUsageToRequestMemory => onNamespaceFillerUsageToRequestMemory(),
            _ => otherwise(Value)
        };

    public void Match(Action onNamespaceFillerUnspecified,
        Action onNamespaceFillerUsageCpu,
        Action onNamespaceFillerUsageMemory,
        Action onNamespaceFillerUsageToRequestCpu,
        Action onNamespaceFillerUsageToRequestMemory,
        Action<string> otherwise)
    {
        if (this == NamespaceFillerUnspecified) onNamespaceFillerUnspecified();
        else if (this == NamespaceFillerUsageCpu) onNamespaceFillerUsageCpu();
        else if (this == NamespaceFillerUsageMemory) onNamespaceFillerUsageMemory();
        else if (this == NamespaceFillerUsageToRequestCpu) onNamespaceFillerUsageToRequestCpu();
        else if (this == NamespaceFillerUsageToRequestMemory) onNamespaceFillerUsageToRequestMemory();
        else otherwise(Value);
    }
}
