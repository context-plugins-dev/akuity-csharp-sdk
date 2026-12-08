using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityKargoV1PruneResourceType>))]
public sealed class AkuityKargoV1PruneResourceType : OpenStringEnum<AkuityKargoV1PruneResourceType>
{
    private AkuityKargoV1PruneResourceType(string value) : base(value)
    {
    }

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeUnspecified = new(
        "PRUNE_RESOURCE_TYPE_UNSPECIFIED");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeAll = new("PRUNE_RESOURCE_TYPE_ALL");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeAgents = new("PRUNE_RESOURCE_TYPE_AGENTS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeProjects = new(
        "PRUNE_RESOURCE_TYPE_PROJECTS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeWarehouses = new(
        "PRUNE_RESOURCE_TYPE_WAREHOUSES");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeStages = new("PRUNE_RESOURCE_TYPE_STAGES");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeAnalysisTemplates = new(
        "PRUNE_RESOURCE_TYPE_ANALYSIS_TEMPLATES");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypePromotionTasks = new(
        "PRUNE_RESOURCE_TYPE_PROMOTION_TASKS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeClusterPromotionTasks = new(
        "PRUNE_RESOURCE_TYPE_CLUSTER_PROMOTION_TASKS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeRepoCredentials = new(
        "PRUNE_RESOURCE_TYPE_REPO_CREDENTIALS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeServiceAccounts = new(
        "PRUNE_RESOURCE_TYPE_SERVICE_ACCOUNTS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeRoles = new("PRUNE_RESOURCE_TYPE_ROLES");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeRoleBindings = new(
        "PRUNE_RESOURCE_TYPE_ROLE_BINDINGS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeConfigmaps = new(
        "PRUNE_RESOURCE_TYPE_CONFIGMAPS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeProjectConfigs = new(
        "PRUNE_RESOURCE_TYPE_PROJECT_CONFIGS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeMessageChannels = new(
        "PRUNE_RESOURCE_TYPE_MESSAGE_CHANNELS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeClusterMessageChannels = new(
        "PRUNE_RESOURCE_TYPE_CLUSTER_MESSAGE_CHANNELS");

    public static readonly AkuityKargoV1PruneResourceType PruneResourceTypeEventRouters = new(
        "PRUNE_RESOURCE_TYPE_EVENT_ROUTERS");

    public TResult Match<TResult>(Func<TResult> onPruneResourceTypeUnspecified,
        Func<TResult> onPruneResourceTypeAll,
        Func<TResult> onPruneResourceTypeAgents,
        Func<TResult> onPruneResourceTypeProjects,
        Func<TResult> onPruneResourceTypeWarehouses,
        Func<TResult> onPruneResourceTypeStages,
        Func<TResult> onPruneResourceTypeAnalysisTemplates,
        Func<TResult> onPruneResourceTypePromotionTasks,
        Func<TResult> onPruneResourceTypeClusterPromotionTasks,
        Func<TResult> onPruneResourceTypeRepoCredentials,
        Func<TResult> onPruneResourceTypeServiceAccounts,
        Func<TResult> onPruneResourceTypeRoles,
        Func<TResult> onPruneResourceTypeRoleBindings,
        Func<TResult> onPruneResourceTypeConfigmaps,
        Func<TResult> onPruneResourceTypeProjectConfigs,
        Func<TResult> onPruneResourceTypeMessageChannels,
        Func<TResult> onPruneResourceTypeClusterMessageChannels,
        Func<TResult> onPruneResourceTypeEventRouters,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PruneResourceTypeUnspecified => onPruneResourceTypeUnspecified(),
            _ when this == PruneResourceTypeAll => onPruneResourceTypeAll(),
            _ when this == PruneResourceTypeAgents => onPruneResourceTypeAgents(),
            _ when this == PruneResourceTypeProjects => onPruneResourceTypeProjects(),
            _ when this == PruneResourceTypeWarehouses => onPruneResourceTypeWarehouses(),
            _ when this == PruneResourceTypeStages => onPruneResourceTypeStages(),
            _ when this == PruneResourceTypeAnalysisTemplates => onPruneResourceTypeAnalysisTemplates(),
            _ when this == PruneResourceTypePromotionTasks => onPruneResourceTypePromotionTasks(),
            _ when this == PruneResourceTypeClusterPromotionTasks => onPruneResourceTypeClusterPromotionTasks(),
            _ when this == PruneResourceTypeRepoCredentials => onPruneResourceTypeRepoCredentials(),
            _ when this == PruneResourceTypeServiceAccounts => onPruneResourceTypeServiceAccounts(),
            _ when this == PruneResourceTypeRoles => onPruneResourceTypeRoles(),
            _ when this == PruneResourceTypeRoleBindings => onPruneResourceTypeRoleBindings(),
            _ when this == PruneResourceTypeConfigmaps => onPruneResourceTypeConfigmaps(),
            _ when this == PruneResourceTypeProjectConfigs => onPruneResourceTypeProjectConfigs(),
            _ when this == PruneResourceTypeMessageChannels => onPruneResourceTypeMessageChannels(),
            _ when this == PruneResourceTypeClusterMessageChannels => onPruneResourceTypeClusterMessageChannels(),
            _ when this == PruneResourceTypeEventRouters => onPruneResourceTypeEventRouters(),
            _ => otherwise(Value)
        };

    public void Match(Action onPruneResourceTypeUnspecified,
        Action onPruneResourceTypeAll,
        Action onPruneResourceTypeAgents,
        Action onPruneResourceTypeProjects,
        Action onPruneResourceTypeWarehouses,
        Action onPruneResourceTypeStages,
        Action onPruneResourceTypeAnalysisTemplates,
        Action onPruneResourceTypePromotionTasks,
        Action onPruneResourceTypeClusterPromotionTasks,
        Action onPruneResourceTypeRepoCredentials,
        Action onPruneResourceTypeServiceAccounts,
        Action onPruneResourceTypeRoles,
        Action onPruneResourceTypeRoleBindings,
        Action onPruneResourceTypeConfigmaps,
        Action onPruneResourceTypeProjectConfigs,
        Action onPruneResourceTypeMessageChannels,
        Action onPruneResourceTypeClusterMessageChannels,
        Action onPruneResourceTypeEventRouters,
        Action<string> otherwise)
    {
        if (this == PruneResourceTypeUnspecified) onPruneResourceTypeUnspecified();
        else if (this == PruneResourceTypeAll) onPruneResourceTypeAll();
        else if (this == PruneResourceTypeAgents) onPruneResourceTypeAgents();
        else if (this == PruneResourceTypeProjects) onPruneResourceTypeProjects();
        else if (this == PruneResourceTypeWarehouses) onPruneResourceTypeWarehouses();
        else if (this == PruneResourceTypeStages) onPruneResourceTypeStages();
        else if (this == PruneResourceTypeAnalysisTemplates) onPruneResourceTypeAnalysisTemplates();
        else if (this == PruneResourceTypePromotionTasks) onPruneResourceTypePromotionTasks();
        else if (this == PruneResourceTypeClusterPromotionTasks) onPruneResourceTypeClusterPromotionTasks();
        else if (this == PruneResourceTypeRepoCredentials) onPruneResourceTypeRepoCredentials();
        else if (this == PruneResourceTypeServiceAccounts) onPruneResourceTypeServiceAccounts();
        else if (this == PruneResourceTypeRoles) onPruneResourceTypeRoles();
        else if (this == PruneResourceTypeRoleBindings) onPruneResourceTypeRoleBindings();
        else if (this == PruneResourceTypeConfigmaps) onPruneResourceTypeConfigmaps();
        else if (this == PruneResourceTypeProjectConfigs) onPruneResourceTypeProjectConfigs();
        else if (this == PruneResourceTypeMessageChannels) onPruneResourceTypeMessageChannels();
        else if (this == PruneResourceTypeClusterMessageChannels) onPruneResourceTypeClusterMessageChannels();
        else if (this == PruneResourceTypeEventRouters) onPruneResourceTypeEventRouters();
        else otherwise(Value);
    }
}
