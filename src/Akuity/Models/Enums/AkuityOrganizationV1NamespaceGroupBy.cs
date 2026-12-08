using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1NamespaceGroupBy>))]
public sealed class AkuityOrganizationV1NamespaceGroupBy : OpenStringEnum<AkuityOrganizationV1NamespaceGroupBy>
{
    private AkuityOrganizationV1NamespaceGroupBy(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1NamespaceGroupBy NamespaceGroupByUnspecified = new(
        "NAMESPACE_GROUP_BY_UNSPECIFIED");

    public static readonly AkuityOrganizationV1NamespaceGroupBy NamespaceGroupByCluster = new(
        "NAMESPACE_GROUP_BY_CLUSTER");

    public TResult Match<TResult>(Func<TResult> onNamespaceGroupByUnspecified,
        Func<TResult> onNamespaceGroupByCluster,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NamespaceGroupByUnspecified => onNamespaceGroupByUnspecified(),
            _ when this == NamespaceGroupByCluster => onNamespaceGroupByCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onNamespaceGroupByUnspecified, Action onNamespaceGroupByCluster, Action<string> otherwise)
    {
        if (this == NamespaceGroupByUnspecified) onNamespaceGroupByUnspecified();
        else if (this == NamespaceGroupByCluster) onNamespaceGroupByCluster();
        else otherwise(Value);
    }
}
