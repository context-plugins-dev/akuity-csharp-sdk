using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1PruneResourceType>))]
public sealed class AkuityArgocdV1PruneResourceType : OpenStringEnum<AkuityArgocdV1PruneResourceType>
{
    private AkuityArgocdV1PruneResourceType(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeUnspecified = new(
        "PRUNE_RESOURCE_TYPE_UNSPECIFIED");

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeAll = new("PRUNE_RESOURCE_TYPE_ALL");

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeClusters = new(
        "PRUNE_RESOURCE_TYPE_CLUSTERS");

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeRepoCredentialSecrets = new(
        "PRUNE_RESOURCE_TYPE_REPO_CREDENTIAL_SECRETS");

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeConfigManagementPlugins = new(
        "PRUNE_RESOURCE_TYPE_CONFIG_MANAGEMENT_PLUGINS");

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeApplications = new(
        "PRUNE_RESOURCE_TYPE_APPLICATIONS");

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeApplicationSets = new(
        "PRUNE_RESOURCE_TYPE_APPLICATION_SETS");

    public static readonly AkuityArgocdV1PruneResourceType PruneResourceTypeAppProjects = new(
        "PRUNE_RESOURCE_TYPE_APP_PROJECTS");

    public TResult Match<TResult>(Func<TResult> onPruneResourceTypeUnspecified,
        Func<TResult> onPruneResourceTypeAll,
        Func<TResult> onPruneResourceTypeClusters,
        Func<TResult> onPruneResourceTypeRepoCredentialSecrets,
        Func<TResult> onPruneResourceTypeConfigManagementPlugins,
        Func<TResult> onPruneResourceTypeApplications,
        Func<TResult> onPruneResourceTypeApplicationSets,
        Func<TResult> onPruneResourceTypeAppProjects,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PruneResourceTypeUnspecified => onPruneResourceTypeUnspecified(),
            _ when this == PruneResourceTypeAll => onPruneResourceTypeAll(),
            _ when this == PruneResourceTypeClusters => onPruneResourceTypeClusters(),
            _ when this == PruneResourceTypeRepoCredentialSecrets => onPruneResourceTypeRepoCredentialSecrets(),
            _ when this == PruneResourceTypeConfigManagementPlugins => onPruneResourceTypeConfigManagementPlugins(),
            _ when this == PruneResourceTypeApplications => onPruneResourceTypeApplications(),
            _ when this == PruneResourceTypeApplicationSets => onPruneResourceTypeApplicationSets(),
            _ when this == PruneResourceTypeAppProjects => onPruneResourceTypeAppProjects(),
            _ => otherwise(Value)
        };

    public void Match(Action onPruneResourceTypeUnspecified,
        Action onPruneResourceTypeAll,
        Action onPruneResourceTypeClusters,
        Action onPruneResourceTypeRepoCredentialSecrets,
        Action onPruneResourceTypeConfigManagementPlugins,
        Action onPruneResourceTypeApplications,
        Action onPruneResourceTypeApplicationSets,
        Action onPruneResourceTypeAppProjects,
        Action<string> otherwise)
    {
        if (this == PruneResourceTypeUnspecified) onPruneResourceTypeUnspecified();
        else if (this == PruneResourceTypeAll) onPruneResourceTypeAll();
        else if (this == PruneResourceTypeClusters) onPruneResourceTypeClusters();
        else if (this == PruneResourceTypeRepoCredentialSecrets) onPruneResourceTypeRepoCredentialSecrets();
        else if (this == PruneResourceTypeConfigManagementPlugins) onPruneResourceTypeConfigManagementPlugins();
        else if (this == PruneResourceTypeApplications) onPruneResourceTypeApplications();
        else if (this == PruneResourceTypeApplicationSets) onPruneResourceTypeApplicationSets();
        else if (this == PruneResourceTypeAppProjects) onPruneResourceTypeAppProjects();
        else otherwise(Value);
    }
}
