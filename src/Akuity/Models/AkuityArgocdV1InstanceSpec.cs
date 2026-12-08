using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1InstanceSpec
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentPermissionsRules")]
    public IReadOnlyList<AkuityArgocdV1AgentPermissionsRule>? AgentPermissionsRules { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("akuityIntelligenceExtension")]
    public AkuityArgocdV1AkuityIntelligenceExtension? AkuityIntelligenceExtension { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appInAnyNamespaceConfig")]
    public AkuityArgocdV1AppInAnyNamespaceConfig? AppInAnyNamespaceConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appReconciliationsRateLimiting")]
    public AkuityArgocdV1AppReconciliationsRateLimiting? AppReconciliationsRateLimiting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appSetDelegate")]
    public AkuityArgocdV1AppSetDelegate? AppSetDelegate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationSetExtension")]
    public AkuityArgocdV1ApplicationSetExtension? ApplicationSetExtension { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appsetPlugins")]
    public IReadOnlyList<AkuityArgocdV1AppsetPlugins>? AppsetPlugins { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appsetPolicy")]
    public AkuityArgocdV1AppsetPolicy? AppsetPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appsetProgressiveSyncsEnabled")]
    public bool? AppsetProgressiveSyncsEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assistantExtensionEnabled")]
    public bool? AssistantExtensionEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditExtensionEnabled")]
    public bool? AuditExtensionEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("backendIpAllowListEnabled")]
    public bool? BackendIpAllowListEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basepath")]
    public string? Basepath { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterAddonsExtension")]
    public AkuityArgocdV1ClusterAddonsExtension? ClusterAddonsExtension { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterCustomizationDefaults")]
    public AkuityArgocdV1ClusterCustomization? ClusterCustomizationDefaults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crossplaneExtension")]
    public AkuityArgocdV1CrossplaneExtension? CrossplaneExtension { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customDeprecatedApis")]
    public IReadOnlyList<AkuityArgocdV1CustomDeprecatedApi>? CustomDeprecatedApis { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("declarativeManagementEnabled")]
    public bool? DeclarativeManagementEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extensions")]
    public IReadOnlyList<AkuityArgocdV1ArgoCdExtensionInstallEntry>? Extensions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fqdn")]
    public string? Fqdn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostAliases")]
    public IReadOnlyList<AkuityArgocdV1HostAliases>? HostAliases { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUpdaterDelegate")]
    public AkuityArgocdV1ImageUpdaterDelegate? ImageUpdaterDelegate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUpdaterEnabled")]
    public bool? ImageUpdaterEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUpdaterVersion")]
    public string? ImageUpdaterVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipAllowList")]
    public IReadOnlyList<AkuityArgocdV1IpAllowListEntry>? IpAllowList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeVisionConfig")]
    public AkuityArgocdV1KubeVisionConfig? KubeVisionConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricsIngressPasswordHash")]
    public string? MetricsIngressPasswordHash { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricsIngressUsername")]
    public string? MetricsIngressUsername { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("multiClusterK8sDashboardEnabled")]
    public bool? MultiClusterK8SDashboardEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privilegedNotificationCluster")]
    public string? PrivilegedNotificationCluster { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repoServerDelegate")]
    public AkuityArgocdV1RepoServerDelegate? RepoServerDelegate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secrets")]
    public AkuityArgocdV1SecretsManagementConfig? Secrets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subdomain")]
    public string? Subdomain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncHistoryExtensionEnabled")]
    public bool? SyncHistoryExtensionEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1InstanceSpec? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentPermissionsRules.ValueEquals(other.AgentPermissionsRules)
            && AkuityIntelligenceExtension.ValueEquals(other.AkuityIntelligenceExtension)
            && AppInAnyNamespaceConfig.ValueEquals(other.AppInAnyNamespaceConfig)
            && AppReconciliationsRateLimiting.ValueEquals(other.AppReconciliationsRateLimiting)
            && AppSetDelegate.ValueEquals(other.AppSetDelegate)
            && ApplicationSetExtension.ValueEquals(other.ApplicationSetExtension)
            && AppsetPlugins.ValueEquals(other.AppsetPlugins)
            && AppsetPolicy.ValueEquals(other.AppsetPolicy)
            && AppsetProgressiveSyncsEnabled.ValueEquals(other.AppsetProgressiveSyncsEnabled)
            && AssistantExtensionEnabled.ValueEquals(other.AssistantExtensionEnabled)
            && AuditExtensionEnabled.ValueEquals(other.AuditExtensionEnabled)
            && BackendIpAllowListEnabled.ValueEquals(other.BackendIpAllowListEnabled)
            && Basepath.ValueEquals(other.Basepath)
            && ClusterAddonsExtension.ValueEquals(other.ClusterAddonsExtension)
            && ClusterCustomizationDefaults.ValueEquals(other.ClusterCustomizationDefaults)
            && CrossplaneExtension.ValueEquals(other.CrossplaneExtension)
            && CustomDeprecatedApis.ValueEquals(other.CustomDeprecatedApis)
            && DeclarativeManagementEnabled.ValueEquals(other.DeclarativeManagementEnabled)
            && Extensions.ValueEquals(other.Extensions)
            && Fqdn.ValueEquals(other.Fqdn)
            && HostAliases.ValueEquals(other.HostAliases)
            && ImageUpdaterDelegate.ValueEquals(other.ImageUpdaterDelegate)
            && ImageUpdaterEnabled.ValueEquals(other.ImageUpdaterEnabled)
            && ImageUpdaterVersion.ValueEquals(other.ImageUpdaterVersion)
            && IpAllowList.ValueEquals(other.IpAllowList)
            && KubeVisionConfig.ValueEquals(other.KubeVisionConfig)
            && MetricsIngressPasswordHash.ValueEquals(other.MetricsIngressPasswordHash)
            && MetricsIngressUsername.ValueEquals(other.MetricsIngressUsername)
            && MultiClusterK8SDashboardEnabled.ValueEquals(other.MultiClusterK8SDashboardEnabled)
            && PrivilegedNotificationCluster.ValueEquals(other.PrivilegedNotificationCluster)
            && RepoServerDelegate.ValueEquals(other.RepoServerDelegate)
            && Secrets.ValueEquals(other.Secrets)
            && Subdomain.ValueEquals(other.Subdomain)
            && SyncHistoryExtensionEnabled.ValueEquals(other.SyncHistoryExtensionEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentPermissionsRules);
        hash.AddValue(AkuityIntelligenceExtension);
        hash.AddValue(AppInAnyNamespaceConfig);
        hash.AddValue(AppReconciliationsRateLimiting);
        hash.AddValue(AppSetDelegate);
        hash.AddValue(ApplicationSetExtension);
        hash.AddValue(AppsetPlugins);
        hash.AddValue(AppsetPolicy);
        hash.AddValue(AppsetProgressiveSyncsEnabled);
        hash.AddValue(AssistantExtensionEnabled);
        hash.AddValue(AuditExtensionEnabled);
        hash.AddValue(BackendIpAllowListEnabled);
        hash.AddValue(Basepath);
        hash.AddValue(ClusterAddonsExtension);
        hash.AddValue(ClusterCustomizationDefaults);
        hash.AddValue(CrossplaneExtension);
        hash.AddValue(CustomDeprecatedApis);
        hash.AddValue(DeclarativeManagementEnabled);
        hash.AddValue(Extensions);
        hash.AddValue(Fqdn);
        hash.AddValue(HostAliases);
        hash.AddValue(ImageUpdaterDelegate);
        hash.AddValue(ImageUpdaterEnabled);
        hash.AddValue(ImageUpdaterVersion);
        hash.AddValue(IpAllowList);
        hash.AddValue(KubeVisionConfig);
        hash.AddValue(MetricsIngressPasswordHash);
        hash.AddValue(MetricsIngressUsername);
        hash.AddValue(MultiClusterK8SDashboardEnabled);
        hash.AddValue(PrivilegedNotificationCluster);
        hash.AddValue(RepoServerDelegate);
        hash.AddValue(Secrets);
        hash.AddValue(Subdomain);
        hash.AddValue(SyncHistoryExtensionEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
