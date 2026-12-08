using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1WorkspaceMemberRole>))]
public sealed class AkuityOrganizationV1WorkspaceMemberRole : OpenStringEnum<AkuityOrganizationV1WorkspaceMemberRole>
{
    private AkuityOrganizationV1WorkspaceMemberRole(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1WorkspaceMemberRole WorkspaceMemberRoleUnspecified = new(
        "WORKSPACE_MEMBER_ROLE_UNSPECIFIED");

    public static readonly AkuityOrganizationV1WorkspaceMemberRole WorkspaceMemberRoleMember = new(
        "WORKSPACE_MEMBER_ROLE_MEMBER");

    public static readonly AkuityOrganizationV1WorkspaceMemberRole WorkspaceMemberRoleAdmin = new(
        "WORKSPACE_MEMBER_ROLE_ADMIN");

    public TResult Match<TResult>(Func<TResult> onWorkspaceMemberRoleUnspecified,
        Func<TResult> onWorkspaceMemberRoleMember,
        Func<TResult> onWorkspaceMemberRoleAdmin,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WorkspaceMemberRoleUnspecified => onWorkspaceMemberRoleUnspecified(),
            _ when this == WorkspaceMemberRoleMember => onWorkspaceMemberRoleMember(),
            _ when this == WorkspaceMemberRoleAdmin => onWorkspaceMemberRoleAdmin(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkspaceMemberRoleUnspecified,
        Action onWorkspaceMemberRoleMember,
        Action onWorkspaceMemberRoleAdmin,
        Action<string> otherwise)
    {
        if (this == WorkspaceMemberRoleUnspecified) onWorkspaceMemberRoleUnspecified();
        else if (this == WorkspaceMemberRoleMember) onWorkspaceMemberRoleMember();
        else if (this == WorkspaceMemberRoleAdmin) onWorkspaceMemberRoleAdmin();
        else otherwise(Value);
    }
}
