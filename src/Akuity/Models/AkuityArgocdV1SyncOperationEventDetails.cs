using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1SyncOperationEventDetails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dryRun")]
    public bool? DryRun { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatedBy")]
    public AkuityArgocdV1OperationInitiator? InitiatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labels")]
    public IReadOnlyDictionary<string, string>? Labels
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("project")]
    public string? Project { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prune")]
    public bool? Prune { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repository")]
    public string? Repository { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public string? Revision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncOptions")]
    public IReadOnlyList<string>? SyncOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1SyncOperationEventDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DryRun.ValueEquals(other.DryRun)
            && InitiatedBy.ValueEquals(other.InitiatedBy)
            && Labels.ValueEquals(other.Labels)
            && Project.ValueEquals(other.Project)
            && Prune.ValueEquals(other.Prune)
            && Repository.ValueEquals(other.Repository)
            && Revision.ValueEquals(other.Revision)
            && SyncOptions.ValueEquals(other.SyncOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DryRun);
        hash.AddValue(InitiatedBy);
        hash.AddValue(Labels);
        hash.AddValue(Project);
        hash.AddValue(Prune);
        hash.AddValue(Repository);
        hash.AddValue(Revision);
        hash.AddValue(SyncOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
