using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1Workspace
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdInstances")]
    public IReadOnlyList<AkuityOrganizationV1WorkspaceArgoCdInstance>? ArgocdInstances { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createTime")]
    public DateTimeOffset? CreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDefault")]
    public bool? IsDefault { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoInstances")]
    public IReadOnlyList<AkuityOrganizationV1WorkspaceKargoInstance>? KargoInstances { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("teamMemberCount")]
    public long? TeamMemberCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userMemberCount")]
    public long? UserMemberCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1Workspace? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ArgocdInstances.ValueEquals(other.ArgocdInstances)
            && CreateTime.ValueEquals(other.CreateTime)
            && Description.ValueEquals(other.Description)
            && Id.ValueEquals(other.Id)
            && IsDefault.ValueEquals(other.IsDefault)
            && KargoInstances.ValueEquals(other.KargoInstances)
            && Name.ValueEquals(other.Name)
            && TeamMemberCount.ValueEquals(other.TeamMemberCount)
            && UserMemberCount.ValueEquals(other.UserMemberCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ArgocdInstances);
        hash.AddValue(CreateTime);
        hash.AddValue(Description);
        hash.AddValue(Id);
        hash.AddValue(IsDefault);
        hash.AddValue(KargoInstances);
        hash.AddValue(Name);
        hash.AddValue(TeamMemberCount);
        hash.AddValue(UserMemberCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
