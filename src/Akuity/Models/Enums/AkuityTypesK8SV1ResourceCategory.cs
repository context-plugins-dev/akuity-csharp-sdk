using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityTypesK8SV1ResourceCategory>))]
public sealed class AkuityTypesK8SV1ResourceCategory : OpenStringEnum<AkuityTypesK8SV1ResourceCategory>
{
    private AkuityTypesK8SV1ResourceCategory(string value) : base(value)
    {
    }

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryUnspecified = new(
        "RESOURCE_CATEGORY_UNSPECIFIED");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryWorkloads = new(
        "RESOURCE_CATEGORY_WORKLOADS");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryNetworking = new(
        "RESOURCE_CATEGORY_NETWORKING");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryStorage = new("RESOURCE_CATEGORY_STORAGE");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryConfiguration = new(
        "RESOURCE_CATEGORY_CONFIGURATION");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryResourcePolicy = new(
        "RESOURCE_CATEGORY_RESOURCE_POLICY");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryRbac = new("RESOURCE_CATEGORY_RBAC");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryClusterManagement = new(
        "RESOURCE_CATEGORY_CLUSTER_MANAGEMENT");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryAdmission = new(
        "RESOURCE_CATEGORY_ADMISSION");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryCustomResource = new(
        "RESOURCE_CATEGORY_CUSTOM_RESOURCE");

    public static readonly AkuityTypesK8SV1ResourceCategory ResourceCategoryOthers = new("RESOURCE_CATEGORY_OTHERS");

    public TResult Match<TResult>(Func<TResult> onResourceCategoryUnspecified,
        Func<TResult> onResourceCategoryWorkloads,
        Func<TResult> onResourceCategoryNetworking,
        Func<TResult> onResourceCategoryStorage,
        Func<TResult> onResourceCategoryConfiguration,
        Func<TResult> onResourceCategoryResourcePolicy,
        Func<TResult> onResourceCategoryRbac,
        Func<TResult> onResourceCategoryClusterManagement,
        Func<TResult> onResourceCategoryAdmission,
        Func<TResult> onResourceCategoryCustomResource,
        Func<TResult> onResourceCategoryOthers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceCategoryUnspecified => onResourceCategoryUnspecified(),
            _ when this == ResourceCategoryWorkloads => onResourceCategoryWorkloads(),
            _ when this == ResourceCategoryNetworking => onResourceCategoryNetworking(),
            _ when this == ResourceCategoryStorage => onResourceCategoryStorage(),
            _ when this == ResourceCategoryConfiguration => onResourceCategoryConfiguration(),
            _ when this == ResourceCategoryResourcePolicy => onResourceCategoryResourcePolicy(),
            _ when this == ResourceCategoryRbac => onResourceCategoryRbac(),
            _ when this == ResourceCategoryClusterManagement => onResourceCategoryClusterManagement(),
            _ when this == ResourceCategoryAdmission => onResourceCategoryAdmission(),
            _ when this == ResourceCategoryCustomResource => onResourceCategoryCustomResource(),
            _ when this == ResourceCategoryOthers => onResourceCategoryOthers(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceCategoryUnspecified,
        Action onResourceCategoryWorkloads,
        Action onResourceCategoryNetworking,
        Action onResourceCategoryStorage,
        Action onResourceCategoryConfiguration,
        Action onResourceCategoryResourcePolicy,
        Action onResourceCategoryRbac,
        Action onResourceCategoryClusterManagement,
        Action onResourceCategoryAdmission,
        Action onResourceCategoryCustomResource,
        Action onResourceCategoryOthers,
        Action<string> otherwise)
    {
        if (this == ResourceCategoryUnspecified) onResourceCategoryUnspecified();
        else if (this == ResourceCategoryWorkloads) onResourceCategoryWorkloads();
        else if (this == ResourceCategoryNetworking) onResourceCategoryNetworking();
        else if (this == ResourceCategoryStorage) onResourceCategoryStorage();
        else if (this == ResourceCategoryConfiguration) onResourceCategoryConfiguration();
        else if (this == ResourceCategoryResourcePolicy) onResourceCategoryResourcePolicy();
        else if (this == ResourceCategoryRbac) onResourceCategoryRbac();
        else if (this == ResourceCategoryClusterManagement) onResourceCategoryClusterManagement();
        else if (this == ResourceCategoryAdmission) onResourceCategoryAdmission();
        else if (this == ResourceCategoryCustomResource) onResourceCategoryCustomResource();
        else if (this == ResourceCategoryOthers) onResourceCategoryOthers();
        else otherwise(Value);
    }
}
