using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1IncidentStatus>))]
public sealed class AkuityOrganizationV1IncidentStatus : OpenStringEnum<AkuityOrganizationV1IncidentStatus>
{
    private AkuityOrganizationV1IncidentStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1IncidentStatus IncidentStatusUnspecified = new(
        "INCIDENT_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1IncidentStatus IncidentStatusResolved = new("INCIDENT_STATUS_RESOLVED");

    public static readonly AkuityOrganizationV1IncidentStatus IncidentStatusUnresolved = new(
        "INCIDENT_STATUS_UNRESOLVED");

    public TResult Match<TResult>(Func<TResult> onIncidentStatusUnspecified,
        Func<TResult> onIncidentStatusResolved,
        Func<TResult> onIncidentStatusUnresolved,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IncidentStatusUnspecified => onIncidentStatusUnspecified(),
            _ when this == IncidentStatusResolved => onIncidentStatusResolved(),
            _ when this == IncidentStatusUnresolved => onIncidentStatusUnresolved(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncidentStatusUnspecified,
        Action onIncidentStatusResolved,
        Action onIncidentStatusUnresolved,
        Action<string> otherwise)
    {
        if (this == IncidentStatusUnspecified) onIncidentStatusUnspecified();
        else if (this == IncidentStatusResolved) onIncidentStatusResolved();
        else if (this == IncidentStatusUnresolved) onIncidentStatusUnresolved();
        else otherwise(Value);
    }
}
