using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1WebhookNotificationDeliveryMetadata
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request")]
    public string? Request { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestHeaders")]
    public IReadOnlyDictionary<string, string>? RequestHeaders
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("response")]
    public string? Response { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseHeaders")]
    public IReadOnlyDictionary<string, string>? ResponseHeaders
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public string? StatusCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1WebhookNotificationDeliveryMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndTime.ValueEquals(other.EndTime)
            && Error.ValueEquals(other.Error)
            && Request.ValueEquals(other.Request)
            && RequestHeaders.ValueEquals(other.RequestHeaders)
            && Response.ValueEquals(other.Response)
            && ResponseHeaders.ValueEquals(other.ResponseHeaders)
            && StartTime.ValueEquals(other.StartTime)
            && StatusCode.ValueEquals(other.StatusCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndTime);
        hash.AddValue(Error);
        hash.AddValue(Request);
        hash.AddValue(RequestHeaders);
        hash.AddValue(Response);
        hash.AddValue(ResponseHeaders);
        hash.AddValue(StartTime);
        hash.AddValue(StatusCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
