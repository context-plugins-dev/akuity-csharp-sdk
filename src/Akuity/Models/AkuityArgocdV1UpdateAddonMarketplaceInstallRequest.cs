using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1UpdateAddonMarketplaceInstallRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dependencies")]
    public IReadOnlyList<AkuityArgocdV1ChartDependency>? Dependencies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("force")]
    public bool? Force { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refresh")]
    public bool? Refresh { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1UpdateAddonMarketplaceInstallRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Dependencies.ValueEquals(other.Dependencies)
            && Force.ValueEquals(other.Force)
            && Id.ValueEquals(other.Id)
            && InstanceId.ValueEquals(other.InstanceId)
            && OrganizationId.ValueEquals(other.OrganizationId)
            && Refresh.ValueEquals(other.Refresh)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Dependencies);
        hash.AddValue(Force);
        hash.AddValue(Id);
        hash.AddValue(InstanceId);
        hash.AddValue(OrganizationId);
        hash.AddValue(Refresh);
        hash.AddValue(WorkspaceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
