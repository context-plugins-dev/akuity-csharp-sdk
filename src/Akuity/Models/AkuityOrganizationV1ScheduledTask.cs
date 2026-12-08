using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;
using Akuity.Models.Enums;

namespace Akuity.Models;

public record AkuityOrganizationV1ScheduledTask
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cronExpression")]
    public string? CronExpression { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionCount")]
    public long? ExecutionCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDescription")]
    public string? JobDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastExecutionTime")]
    public DateTimeOffset? LastExecutionTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextExecutionTime")]
    public DateTimeOffset? NextExecutionTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public string? Schedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledTaskNumber")]
    public long? ScheduledTaskNumber { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slackChannelNames")]
    public IReadOnlyList<string>? SlackChannelNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public AkuityOrganizationV1ScheduledTaskStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ScheduledTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CronExpression.ValueEquals(other.CronExpression)
            && ExecutionCount.ValueEquals(other.ExecutionCount)
            && JobDescription.ValueEquals(other.JobDescription)
            && LastExecutionTime.ValueEquals(other.LastExecutionTime)
            && NextExecutionTime.ValueEquals(other.NextExecutionTime)
            && Schedule.ValueEquals(other.Schedule)
            && ScheduledTaskNumber.ValueEquals(other.ScheduledTaskNumber)
            && SlackChannelNames.ValueEquals(other.SlackChannelNames)
            && Status.ValueEquals(other.Status)
            && Title.ValueEquals(other.Title)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CronExpression);
        hash.AddValue(ExecutionCount);
        hash.AddValue(JobDescription);
        hash.AddValue(LastExecutionTime);
        hash.AddValue(NextExecutionTime);
        hash.AddValue(Schedule);
        hash.AddValue(ScheduledTaskNumber);
        hash.AddValue(SlackChannelNames);
        hash.AddValue(Status);
        hash.AddValue(Title);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
