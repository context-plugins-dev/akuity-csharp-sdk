using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1AiConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdSlackChannels")]
    public IReadOnlyList<string>? ArgocdSlackChannels { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("argocdSlackService")]
    public string? ArgocdSlackService { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incidents")]
    public AkuityArgocdV1IncidentsConfig? Incidents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runbooks")]
    public IReadOnlyList<AkuityArgocdV1Runbook>? Runbooks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1AiConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ArgocdSlackChannels.ValueEquals(other.ArgocdSlackChannels)
            && ArgocdSlackService.ValueEquals(other.ArgocdSlackService)
            && Incidents.ValueEquals(other.Incidents)
            && Runbooks.ValueEquals(other.Runbooks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ArgocdSlackChannels);
        hash.AddValue(ArgocdSlackService);
        hash.AddValue(Incidents);
        hash.AddValue(Runbooks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
