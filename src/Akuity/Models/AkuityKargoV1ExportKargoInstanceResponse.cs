using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1ExportKargoInstanceResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agents")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Agents
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("analysisTemplates")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? AnalysisTemplates
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterMessageChannels")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? ClusterMessageChannels
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterPromotionTasks")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? ClusterPromotionTasks
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configmaps")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Configmaps
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventRouters")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? EventRouters
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargo")]
    public IReadOnlyDictionary<string, JsonElement>? Kargo
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoConfigmap")]
    public IReadOnlyDictionary<string, JsonElement>? KargoConfigmap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messageChannels")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? MessageChannels
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectConfigs")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? ProjectConfigs
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projects")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Projects
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("promotionTasks")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? PromotionTasks
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleBindings")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? RoleBindings
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roles")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Roles
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccounts")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? ServiceAccounts
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stages")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Stages
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warehouses")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Warehouses
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1ExportKargoInstanceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Agents.ValueEquals(other.Agents)
            && AnalysisTemplates.ValueEquals(other.AnalysisTemplates)
            && ClusterMessageChannels.ValueEquals(other.ClusterMessageChannels)
            && ClusterPromotionTasks.ValueEquals(other.ClusterPromotionTasks)
            && Configmaps.ValueEquals(other.Configmaps)
            && EventRouters.ValueEquals(other.EventRouters)
            && Kargo.ValueEquals(other.Kargo)
            && KargoConfigmap.ValueEquals(other.KargoConfigmap)
            && MessageChannels.ValueEquals(other.MessageChannels)
            && ProjectConfigs.ValueEquals(other.ProjectConfigs)
            && Projects.ValueEquals(other.Projects)
            && PromotionTasks.ValueEquals(other.PromotionTasks)
            && RoleBindings.ValueEquals(other.RoleBindings)
            && Roles.ValueEquals(other.Roles)
            && ServiceAccounts.ValueEquals(other.ServiceAccounts)
            && Stages.ValueEquals(other.Stages)
            && Warehouses.ValueEquals(other.Warehouses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Agents);
        hash.AddValue(AnalysisTemplates);
        hash.AddValue(ClusterMessageChannels);
        hash.AddValue(ClusterPromotionTasks);
        hash.AddValue(Configmaps);
        hash.AddValue(EventRouters);
        hash.AddValue(Kargo);
        hash.AddValue(KargoConfigmap);
        hash.AddValue(MessageChannels);
        hash.AddValue(ProjectConfigs);
        hash.AddValue(Projects);
        hash.AddValue(PromotionTasks);
        hash.AddValue(RoleBindings);
        hash.AddValue(Roles);
        hash.AddValue(ServiceAccounts);
        hash.AddValue(Stages);
        hash.AddValue(Warehouses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
