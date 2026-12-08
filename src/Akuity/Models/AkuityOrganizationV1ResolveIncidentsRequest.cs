using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityOrganizationV1ResolveIncidentsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("application")]
    public string? Application { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applyToAll")]
    public bool? ApplyToAll { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterId")]
    public string? ClusterId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentIds")]
    public IReadOnlyList<string>? IncidentIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidentStatus")]
    public AkuityOrganizationV1IncidentStatus? IncidentStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoInstanceId")]
    public string? KargoInstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kargoProject")]
    public string? KargoProject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationId")]
    public string? OrganizationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolved")]
    public bool? Resolved { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("titleContains")]
    public string? TitleContains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ResolveIncidentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Application.ValueEquals(other.Application)
            && ApplyToAll.ValueEquals(other.ApplyToAll)
            && ClusterId.ValueEquals(other.ClusterId)
            && IncidentIds.ValueEquals(other.IncidentIds)
            && IncidentStatus.ValueEquals(other.IncidentStatus)
            && InstanceId.ValueEquals(other.InstanceId)
            && KargoInstanceId.ValueEquals(other.KargoInstanceId)
            && KargoProject.ValueEquals(other.KargoProject)
            && Namespace.ValueEquals(other.Namespace)
            && OrganizationId.ValueEquals(other.OrganizationId)
            && Resolved.ValueEquals(other.Resolved)
            && TitleContains.ValueEquals(other.TitleContains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Application);
        hash.AddValue(ApplyToAll);
        hash.AddValue(ClusterId);
        hash.AddValue(IncidentIds);
        hash.AddValue(IncidentStatus);
        hash.AddValue(InstanceId);
        hash.AddValue(KargoInstanceId);
        hash.AddValue(KargoProject);
        hash.AddValue(Namespace);
        hash.AddValue(OrganizationId);
        hash.AddValue(Resolved);
        hash.AddValue(TitleContains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
