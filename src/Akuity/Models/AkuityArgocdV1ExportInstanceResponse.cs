using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1ExportInstanceResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appProjects")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? AppProjects
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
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
    [JsonPropertyName("imageUpdaterConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? ImageUpdaterConfigmap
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1ExportInstanceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AppProjects.ValueEquals(other.AppProjects)
            && ApplicationSets.ValueEquals(other.ApplicationSets)
            && Applications.ValueEquals(other.Applications)
            && Argocd.ValueEquals(other.Argocd)
            && ArgocdConfigmap.ValueEquals(other.ArgocdConfigmap)
            && ArgocdKnownHostsConfigmap.ValueEquals(other.ArgocdKnownHostsConfigmap)
            && ArgocdRbacConfigmap.ValueEquals(other.ArgocdRbacConfigmap)
            && ArgocdTlsCertsConfigmap.ValueEquals(other.ArgocdTlsCertsConfigmap)
            && Clusters.ValueEquals(other.Clusters)
            && ConfigManagementPlugins.ValueEquals(other.ConfigManagementPlugins)
            && ImageUpdaterConfigmap.ValueEquals(other.ImageUpdaterConfigmap)
            && ImageUpdaterSshConfigmap.ValueEquals(other.ImageUpdaterSshConfigmap)
            && NotificationsConfigmap.ValueEquals(other.NotificationsConfigmap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AppProjects);
        hash.AddValue(ApplicationSets);
        hash.AddValue(Applications);
        hash.AddValue(Argocd);
        hash.AddValue(ArgocdConfigmap);
        hash.AddValue(ArgocdKnownHostsConfigmap);
        hash.AddValue(ArgocdRbacConfigmap);
        hash.AddValue(ArgocdTlsCertsConfigmap);
        hash.AddValue(Clusters);
        hash.AddValue(ConfigManagementPlugins);
        hash.AddValue(ImageUpdaterConfigmap);
        hash.AddValue(ImageUpdaterSshConfigmap);
        hash.AddValue(NotificationsConfigmap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
