using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityArgocdV1SourceUpdateResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attempts")]
    public int? Attempts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancelled")]
    public bool? Cancelled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changes")]
    public IReadOnlyDictionary<string, JsonElement>? Changes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitSha")]
    public string? CommitSha { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedTimestamp")]
    public DateTimeOffset? CompletedTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiator")]
    public string? Initiator { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimestamp")]
    public DateTimeOffset? StartTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityArgocdV1SourceUpdateResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attempts.ValueEquals(other.Attempts)
            && Cancelled.ValueEquals(other.Cancelled)
            && Changes.ValueEquals(other.Changes)
            && CommitSha.ValueEquals(other.CommitSha)
            && CompletedTimestamp.ValueEquals(other.CompletedTimestamp)
            && Error.ValueEquals(other.Error)
            && Initiator.ValueEquals(other.Initiator)
            && StartTimestamp.ValueEquals(other.StartTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attempts);
        hash.AddValue(Cancelled);
        hash.AddValue(Changes);
        hash.AddValue(CommitSha);
        hash.AddValue(CompletedTimestamp);
        hash.AddValue(Error);
        hash.AddValue(Initiator);
        hash.AddValue(StartTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
