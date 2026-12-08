using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityTypesFeaturesV1FeatureStatuses
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aiAssistantStats")]
    public AkuityTypesFeaturesV1FeatureStatus? AiAssistantStats { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aiSupportEngineer")]
    public AkuityTypesFeaturesV1FeatureStatus? AiSupportEngineer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("akiAiModelSelection")]
    public AkuityTypesFeaturesV1FeatureStatus? AkiAiModelSelection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("akiPermissionModel")]
    public AkuityTypesFeaturesV1FeatureStatus? AkiPermissionModel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("akuityArgocdExtensions")]
    public AkuityTypesFeaturesV1FeatureStatus? AkuityArgocdExtensions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appOfApps")]
    public AkuityTypesFeaturesV1FeatureStatus? AppOfApps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationSetController")]
    public AkuityTypesFeaturesV1FeatureStatus? ApplicationSetController { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdAgentStateReplication")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdAgentStateReplication { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdClusterIntegration")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdClusterIntegration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdCustomDomain")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdCustomDomain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdCustomStyles")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdCustomStyles { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdCustomSubdomain")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdCustomSubdomain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdDeepLinks")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdDeepLinks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdFlexibleArchitecture")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdFlexibleArchitecture { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdHaControlPlane")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdHaControlPlane { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdSso")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdSso { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdUpboundIntegration")]
    public AkuityTypesFeaturesV1FeatureStatus? ArgocdUpboundIntegration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditArchive")]
    public AkuityTypesFeaturesV1FeatureStatus? AuditArchive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditRecordExport")]
    public AkuityTypesFeaturesV1FeatureStatus? AuditRecordExport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoscaler")]
    public AkuityTypesFeaturesV1FeatureStatus? Autoscaler { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterAutoscaler")]
    public AkuityTypesFeaturesV1FeatureStatus? ClusterAutoscaler { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configManagementPlugins")]
    public AkuityTypesFeaturesV1FeatureStatus? ConfigManagementPlugins { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("controllerProcessorAutoscaling")]
    public AkuityTypesFeaturesV1FeatureStatus? ControllerProcessorAutoscaling { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customRoles")]
    public AkuityTypesFeaturesV1FeatureStatus? CustomRoles { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dragonflyDb")]
    public AkuityTypesFeaturesV1FeatureStatus? DragonflyDb { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eksAddon")]
    public AkuityTypesFeaturesV1FeatureStatus? EksAddon { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fleetManagement")]
    public AkuityTypesFeaturesV1FeatureStatus? FleetManagement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k3sDbCredRotation")]
    public AkuityTypesFeaturesV1FeatureStatus? K3SDbCredRotation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k3sProxyInformers")]
    public AkuityTypesFeaturesV1FeatureStatus? K3SProxyInformers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("k3sTrafficReduction")]
    public AkuityTypesFeaturesV1FeatureStatus? K3STrafficReduction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargo")]
    public AkuityTypesFeaturesV1FeatureStatus? Kargo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoAnalysisLogs")]
    public AkuityTypesFeaturesV1FeatureStatus? KargoAnalysisLogs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoEnterprise")]
    public AkuityTypesFeaturesV1FeatureStatus? KargoEnterprise { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiClusterK8sDashboard")]
    public AkuityTypesFeaturesV1FeatureStatus? MultiClusterK8SDashboard { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiFactorAuth")]
    public AkuityTypesFeaturesV1FeatureStatus? MultiFactorAuth { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notification")]
    public AkuityTypesFeaturesV1FeatureStatus? Notification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oidcMap")]
    public AkuityTypesFeaturesV1FeatureStatus? OidcMap { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgbouncer")]
    public AkuityTypesFeaturesV1FeatureStatus? Pgbouncer { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pgpool")]
    public AkuityTypesFeaturesV1FeatureStatus? Pgpool { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redisTrafficReduction")]
    public AkuityTypesFeaturesV1FeatureStatus? RedisTrafficReduction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relaxedClusterNameValidation")]
    public AkuityTypesFeaturesV1FeatureStatus? RelaxedClusterNameValidation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopedApiKeys")]
    public AkuityTypesFeaturesV1FeatureStatus? ScopedApiKeys { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretManagement")]
    public AkuityTypesFeaturesV1FeatureStatus? SecretManagement { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shards")]
    public IReadOnlyList<string>? Shards { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sso")]
    public AkuityTypesFeaturesV1FeatureStatus? Sso { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("team")]
    public AkuityTypesFeaturesV1FeatureStatus? Team { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uiExtensionsV2")]
    public AkuityTypesFeaturesV1FeatureStatus? UiExtensionsV2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaces")]
    public AkuityTypesFeaturesV1FeatureStatus? Workspaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityTypesFeaturesV1FeatureStatuses? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AiAssistantStats.ValueEquals(other.AiAssistantStats)
            && AiSupportEngineer.ValueEquals(other.AiSupportEngineer)
            && AkiAiModelSelection.ValueEquals(other.AkiAiModelSelection)
            && AkiPermissionModel.ValueEquals(other.AkiPermissionModel)
            && AkuityArgocdExtensions.ValueEquals(other.AkuityArgocdExtensions)
            && AppOfApps.ValueEquals(other.AppOfApps)
            && ApplicationSetController.ValueEquals(other.ApplicationSetController)
            && ArgocdAgentStateReplication.ValueEquals(other.ArgocdAgentStateReplication)
            && ArgocdClusterIntegration.ValueEquals(other.ArgocdClusterIntegration)
            && ArgocdCustomDomain.ValueEquals(other.ArgocdCustomDomain)
            && ArgocdCustomStyles.ValueEquals(other.ArgocdCustomStyles)
            && ArgocdCustomSubdomain.ValueEquals(other.ArgocdCustomSubdomain)
            && ArgocdDeepLinks.ValueEquals(other.ArgocdDeepLinks)
            && ArgocdFlexibleArchitecture.ValueEquals(other.ArgocdFlexibleArchitecture)
            && ArgocdHaControlPlane.ValueEquals(other.ArgocdHaControlPlane)
            && ArgocdSso.ValueEquals(other.ArgocdSso)
            && ArgocdUpboundIntegration.ValueEquals(other.ArgocdUpboundIntegration)
            && AuditArchive.ValueEquals(other.AuditArchive)
            && AuditRecordExport.ValueEquals(other.AuditRecordExport)
            && Autoscaler.ValueEquals(other.Autoscaler)
            && ClusterAutoscaler.ValueEquals(other.ClusterAutoscaler)
            && ConfigManagementPlugins.ValueEquals(other.ConfigManagementPlugins)
            && ControllerProcessorAutoscaling.ValueEquals(other.ControllerProcessorAutoscaling)
            && CustomRoles.ValueEquals(other.CustomRoles)
            && DragonflyDb.ValueEquals(other.DragonflyDb)
            && EksAddon.ValueEquals(other.EksAddon)
            && FleetManagement.ValueEquals(other.FleetManagement)
            && K3SDbCredRotation.ValueEquals(other.K3SDbCredRotation)
            && K3SProxyInformers.ValueEquals(other.K3SProxyInformers)
            && K3STrafficReduction.ValueEquals(other.K3STrafficReduction)
            && Kargo.ValueEquals(other.Kargo)
            && KargoAnalysisLogs.ValueEquals(other.KargoAnalysisLogs)
            && KargoEnterprise.ValueEquals(other.KargoEnterprise)
            && MultiClusterK8SDashboard.ValueEquals(other.MultiClusterK8SDashboard)
            && MultiFactorAuth.ValueEquals(other.MultiFactorAuth)
            && Notification.ValueEquals(other.Notification)
            && OidcMap.ValueEquals(other.OidcMap)
            && Pgbouncer.ValueEquals(other.Pgbouncer)
            && Pgpool.ValueEquals(other.Pgpool)
            && RedisTrafficReduction.ValueEquals(other.RedisTrafficReduction)
            && RelaxedClusterNameValidation.ValueEquals(other.RelaxedClusterNameValidation)
            && ScopedApiKeys.ValueEquals(other.ScopedApiKeys)
            && SecretManagement.ValueEquals(other.SecretManagement)
            && Shards.ValueEquals(other.Shards)
            && Sso.ValueEquals(other.Sso)
            && Team.ValueEquals(other.Team)
            && UiExtensionsV2.ValueEquals(other.UiExtensionsV2)
            && Workspaces.ValueEquals(other.Workspaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AiAssistantStats);
        hash.AddValue(AiSupportEngineer);
        hash.AddValue(AkiAiModelSelection);
        hash.AddValue(AkiPermissionModel);
        hash.AddValue(AkuityArgocdExtensions);
        hash.AddValue(AppOfApps);
        hash.AddValue(ApplicationSetController);
        hash.AddValue(ArgocdAgentStateReplication);
        hash.AddValue(ArgocdClusterIntegration);
        hash.AddValue(ArgocdCustomDomain);
        hash.AddValue(ArgocdCustomStyles);
        hash.AddValue(ArgocdCustomSubdomain);
        hash.AddValue(ArgocdDeepLinks);
        hash.AddValue(ArgocdFlexibleArchitecture);
        hash.AddValue(ArgocdHaControlPlane);
        hash.AddValue(ArgocdSso);
        hash.AddValue(ArgocdUpboundIntegration);
        hash.AddValue(AuditArchive);
        hash.AddValue(AuditRecordExport);
        hash.AddValue(Autoscaler);
        hash.AddValue(ClusterAutoscaler);
        hash.AddValue(ConfigManagementPlugins);
        hash.AddValue(ControllerProcessorAutoscaling);
        hash.AddValue(CustomRoles);
        hash.AddValue(DragonflyDb);
        hash.AddValue(EksAddon);
        hash.AddValue(FleetManagement);
        hash.AddValue(K3SDbCredRotation);
        hash.AddValue(K3SProxyInformers);
        hash.AddValue(K3STrafficReduction);
        hash.AddValue(Kargo);
        hash.AddValue(KargoAnalysisLogs);
        hash.AddValue(KargoEnterprise);
        hash.AddValue(MultiClusterK8SDashboard);
        hash.AddValue(MultiFactorAuth);
        hash.AddValue(Notification);
        hash.AddValue(OidcMap);
        hash.AddValue(Pgbouncer);
        hash.AddValue(Pgpool);
        hash.AddValue(RedisTrafficReduction);
        hash.AddValue(RelaxedClusterNameValidation);
        hash.AddValue(ScopedApiKeys);
        hash.AddValue(SecretManagement);
        hash.AddValue(Shards);
        hash.AddValue(Sso);
        hash.AddValue(Team);
        hash.AddValue(UiExtensionsV2);
        hash.AddValue(Workspaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
