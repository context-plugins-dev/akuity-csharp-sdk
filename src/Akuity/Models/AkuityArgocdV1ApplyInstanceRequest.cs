using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityArgocdV1ApplyInstanceRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appProjects")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? AppProjects
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationSetSecret")]
    public IReadOnlyDictionary<string, JsonElement>? ApplicationSetSecret
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationSets")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? ApplicationSets
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applications")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Applications
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocd")]
    public IReadOnlyDictionary<string, JsonElement>? Argocd
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? ArgocdConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdKnownHostsConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? ArgocdKnownHostsConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdRbacConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? ArgocdRbacConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdSecret")]
    public IReadOnlyDictionary<string, JsonElement>? ArgocdSecret
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdTlsCertsConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? ArgocdTlsCertsConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusters")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Clusters
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configManagementPlugins")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? ConfigManagementPlugins
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idType")]
    public AkuityTypesIdV1Type? IdType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUpdaterConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? ImageUpdaterConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUpdaterSecret")]
    public IReadOnlyDictionary<string, JsonElement>? ImageUpdaterSecret
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUpdaterSshConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? ImageUpdaterSshConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationsConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? NotificationsConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationsSecret")]
    public IReadOnlyDictionary<string, JsonElement>? NotificationsSecret
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pruneClusters")]
    public bool? PruneClusters { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pruneRepoCredentialSecrets")]
    public bool? PruneRepoCredentialSecrets { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pruneResourceTypes")]
    public IReadOnlyList<AkuityArgocdV1PruneResourceType>? PruneResourceTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repoCredentialSecrets")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? RepoCredentialSecrets
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repoTemplateCredentialSecrets")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? RepoTemplateCredentialSecrets
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ApplyInstanceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppProjects.ValueEquals(other.AppProjects)
            && ApplicationSetSecret.ValueEquals(other.ApplicationSetSecret)
            && ApplicationSets.ValueEquals(other.ApplicationSets)
            && Applications.ValueEquals(other.Applications)
            && Argocd.ValueEquals(other.Argocd)
            && ArgocdConfigmap.ValueEquals(other.ArgocdConfigmap)
            && ArgocdKnownHostsConfigmap.ValueEquals(other.ArgocdKnownHostsConfigmap)
            && ArgocdRbacConfigmap.ValueEquals(other.ArgocdRbacConfigmap)
            && ArgocdSecret.ValueEquals(other.ArgocdSecret)
            && ArgocdTlsCertsConfigmap.ValueEquals(other.ArgocdTlsCertsConfigmap)
            && Clusters.ValueEquals(other.Clusters)
            && ConfigManagementPlugins.ValueEquals(other.ConfigManagementPlugins)
            && Id.ValueEquals(other.Id)
            && IdType.ValueEquals(other.IdType)
            && ImageUpdaterConfigmap.ValueEquals(other.ImageUpdaterConfigmap)
            && ImageUpdaterSecret.ValueEquals(other.ImageUpdaterSecret)
            && ImageUpdaterSshConfigmap.ValueEquals(other.ImageUpdaterSshConfigmap)
            && NotificationsConfigmap.ValueEquals(other.NotificationsConfigmap)
            && NotificationsSecret.ValueEquals(other.NotificationsSecret)
            && OrganizationId.ValueEquals(other.OrganizationId)
            && PruneClusters.ValueEquals(other.PruneClusters)
            && PruneRepoCredentialSecrets.ValueEquals(other.PruneRepoCredentialSecrets)
            && PruneResourceTypes.ValueEquals(other.PruneResourceTypes)
            && RepoCredentialSecrets.ValueEquals(other.RepoCredentialSecrets)
            && RepoTemplateCredentialSecrets.ValueEquals(other.RepoTemplateCredentialSecrets)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppProjects);
        hash.AddValue(ApplicationSetSecret);
        hash.AddValue(ApplicationSets);
        hash.AddValue(Applications);
        hash.AddValue(Argocd);
        hash.AddValue(ArgocdConfigmap);
        hash.AddValue(ArgocdKnownHostsConfigmap);
        hash.AddValue(ArgocdRbacConfigmap);
        hash.AddValue(ArgocdSecret);
        hash.AddValue(ArgocdTlsCertsConfigmap);
        hash.AddValue(Clusters);
        hash.AddValue(ConfigManagementPlugins);
        hash.AddValue(Id);
        hash.AddValue(IdType);
        hash.AddValue(ImageUpdaterConfigmap);
        hash.AddValue(ImageUpdaterSecret);
        hash.AddValue(ImageUpdaterSshConfigmap);
        hash.AddValue(NotificationsConfigmap);
        hash.AddValue(NotificationsSecret);
        hash.AddValue(OrganizationId);
        hash.AddValue(PruneClusters);
        hash.AddValue(PruneRepoCredentialSecrets);
        hash.AddValue(PruneResourceTypes);
        hash.AddValue(RepoCredentialSecrets);
        hash.AddValue(RepoTemplateCredentialSecrets);
        hash.AddValue(WorkspaceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
