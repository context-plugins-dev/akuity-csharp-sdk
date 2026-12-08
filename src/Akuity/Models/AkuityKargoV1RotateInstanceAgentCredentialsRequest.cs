using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityKargoV1RotateInstanceAgentCredentialsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentNames")]
    public IReadOnlyList<string>? AgentNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allAgents")]
    public bool? AllAgents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceId")]
    public string? WorkspaceId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityKargoV1RotateInstanceAgentCredentialsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentNames.ValueEquals(other.AgentNames)
            && AllAgents.ValueEquals(other.AllAgents)
            && InstanceId.ValueEquals(other.InstanceId)
            && OrganizationId.ValueEquals(other.OrganizationId)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentNames);
        hash.AddValue(AllAgents);
        hash.AddValue(InstanceId);
        hash.AddValue(OrganizationId);
        hash.AddValue(WorkspaceId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
