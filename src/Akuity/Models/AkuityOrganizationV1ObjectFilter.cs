using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1ObjectFilter
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeChildObjects")]
    public bool? IncludeChildObjects { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectGroup")]
    public IReadOnlyList<string>? ObjectGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectKind")]
    public IReadOnlyList<string>? ObjectKind { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectName")]
    public IReadOnlyList<string>? ObjectName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectParentApplicationName")]
    public IReadOnlyList<string>? ObjectParentApplicationName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectParentKargoProjectName")]
    public IReadOnlyList<string>? ObjectParentKargoProjectName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectParentName")]
    public IReadOnlyList<string>? ObjectParentName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectParentParentName")]
    public IReadOnlyList<string>? ObjectParentParentName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ObjectFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && IncludeChildObjects.ValueEquals(other.IncludeChildObjects)
            && ObjectGroup.ValueEquals(other.ObjectGroup)
            && ObjectKind.ValueEquals(other.ObjectKind)
            && ObjectName.ValueEquals(other.ObjectName)
            && ObjectParentApplicationName.ValueEquals(other.ObjectParentApplicationName)
            && ObjectParentKargoProjectName.ValueEquals(other.ObjectParentKargoProjectName)
            && ObjectParentName.ValueEquals(other.ObjectParentName)
            && ObjectParentParentName.ValueEquals(other.ObjectParentParentName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(IncludeChildObjects);
        hash.AddValue(ObjectGroup);
        hash.AddValue(ObjectKind);
        hash.AddValue(ObjectName);
        hash.AddValue(ObjectParentApplicationName);
        hash.AddValue(ObjectParentKargoProjectName);
        hash.AddValue(ObjectParentName);
        hash.AddValue(ObjectParentParentName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
