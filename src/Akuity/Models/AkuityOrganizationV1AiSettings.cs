using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1AiSettings
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customModels")]
    public IReadOnlyList<AkuityOrganizationV1AiCustomModel>? CustomModels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelVersion")]
    public string? ModelVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolPolicies")]
    public IReadOnlyList<AkuityOrganizationV1AiToolPolicy>? ToolPolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1AiSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomModels.ValueEquals(other.CustomModels)
            && ModelVersion.ValueEquals(other.ModelVersion)
            && ToolPolicies.ValueEquals(other.ToolPolicies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomModels);
        hash.AddValue(ModelVersion);
        hash.AddValue(ToolPolicies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
