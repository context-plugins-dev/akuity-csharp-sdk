using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityArgocdV1SyncOperationGroupField>))]
public sealed class AkuityArgocdV1SyncOperationGroupField : OpenStringEnum<AkuityArgocdV1SyncOperationGroupField>
{
    private AkuityArgocdV1SyncOperationGroupField(string value) : base(value)
    {
    }

    public static readonly AkuityArgocdV1SyncOperationGroupField SyncOperationGroupFieldUnspecified = new(
        "SYNC_OPERATION_GROUP_FIELD_UNSPECIFIED");

    public static readonly AkuityArgocdV1SyncOperationGroupField SyncOperationGroupFieldApps = new(
        "SYNC_OPERATION_GROUP_FIELD_APPS");

    public static readonly AkuityArgocdV1SyncOperationGroupField SyncOperationGroupFieldProjects = new(
        "SYNC_OPERATION_GROUP_FIELD_PROJECTS");

    public static readonly AkuityArgocdV1SyncOperationGroupField SyncOperationGroupFieldInitiators = new(
        "SYNC_OPERATION_GROUP_FIELD_INITIATORS");

    public static readonly AkuityArgocdV1SyncOperationGroupField SyncOperationGroupFieldInstanceNames = new(
        "SYNC_OPERATION_GROUP_FIELD_INSTANCE_NAMES");

    public static readonly AkuityArgocdV1SyncOperationGroupField SyncOperationGroupFieldStatus = new(
        "SYNC_OPERATION_GROUP_FIELD_STATUS");

    public TResult Match<TResult>(Func<TResult> onSyncOperationGroupFieldUnspecified,
        Func<TResult> onSyncOperationGroupFieldApps,
        Func<TResult> onSyncOperationGroupFieldProjects,
        Func<TResult> onSyncOperationGroupFieldInitiators,
        Func<TResult> onSyncOperationGroupFieldInstanceNames,
        Func<TResult> onSyncOperationGroupFieldStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SyncOperationGroupFieldUnspecified => onSyncOperationGroupFieldUnspecified(),
            _ when this == SyncOperationGroupFieldApps => onSyncOperationGroupFieldApps(),
            _ when this == SyncOperationGroupFieldProjects => onSyncOperationGroupFieldProjects(),
            _ when this == SyncOperationGroupFieldInitiators => onSyncOperationGroupFieldInitiators(),
            _ when this == SyncOperationGroupFieldInstanceNames => onSyncOperationGroupFieldInstanceNames(),
            _ when this == SyncOperationGroupFieldStatus => onSyncOperationGroupFieldStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onSyncOperationGroupFieldUnspecified,
        Action onSyncOperationGroupFieldApps,
        Action onSyncOperationGroupFieldProjects,
        Action onSyncOperationGroupFieldInitiators,
        Action onSyncOperationGroupFieldInstanceNames,
        Action onSyncOperationGroupFieldStatus,
        Action<string> otherwise)
    {
        if (this == SyncOperationGroupFieldUnspecified) onSyncOperationGroupFieldUnspecified();
        else if (this == SyncOperationGroupFieldApps) onSyncOperationGroupFieldApps();
        else if (this == SyncOperationGroupFieldProjects) onSyncOperationGroupFieldProjects();
        else if (this == SyncOperationGroupFieldInitiators) onSyncOperationGroupFieldInitiators();
        else if (this == SyncOperationGroupFieldInstanceNames) onSyncOperationGroupFieldInstanceNames();
        else if (this == SyncOperationGroupFieldStatus) onSyncOperationGroupFieldStatus();
        else otherwise(Value);
    }
}
