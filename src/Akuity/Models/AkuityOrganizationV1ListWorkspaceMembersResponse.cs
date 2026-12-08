using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Akuity.Core.Extensions;
using Akuity.Core.Models;

namespace Akuity.Models;

public record AkuityOrganizationV1ListWorkspaceMembersResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("teamMemberCount")]
    public long? TeamMemberCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userMemberCount")]
    public long? UserMemberCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaceMembers")]
    public IReadOnlyList<AkuityOrganizationV1WorkspaceMember>? WorkspaceMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AkuityOrganizationV1ListWorkspaceMembersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TeamMemberCount.ValueEquals(other.TeamMemberCount)
            && UserMemberCount.ValueEquals(other.UserMemberCount)
            && WorkspaceMembers.ValueEquals(other.WorkspaceMembers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TeamMemberCount);
        hash.AddValue(UserMemberCount);
        hash.AddValue(WorkspaceMembers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
