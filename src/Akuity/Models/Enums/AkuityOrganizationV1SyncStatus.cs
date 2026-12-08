using System;
using System.Text.Json.Serialization;
using Akuity.Core.Enum;

namespace Akuity.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AkuityOrganizationV1SyncStatus>))]
public sealed class AkuityOrganizationV1SyncStatus : OpenStringEnum<AkuityOrganizationV1SyncStatus>
{
    private AkuityOrganizationV1SyncStatus(string value) : base(value)
    {
    }

    public static readonly AkuityOrganizationV1SyncStatus SyncStatusUnspecified = new("SYNC_STATUS_UNSPECIFIED");

    public static readonly AkuityOrganizationV1SyncStatus SyncStatusSynced = new("SYNC_STATUS_SYNCED");

    public static readonly AkuityOrganizationV1SyncStatus SyncStatusOutOfSync = new("SYNC_STATUS_OUT_OF_SYNC");

    public static readonly AkuityOrganizationV1SyncStatus SyncStatusUnknown = new("SYNC_STATUS_UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onSyncStatusUnspecified,
        Func<TResult> onSyncStatusSynced,
        Func<TResult> onSyncStatusOutOfSync,
        Func<TResult> onSyncStatusUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SyncStatusUnspecified => onSyncStatusUnspecified(),
            _ when this == SyncStatusSynced => onSyncStatusSynced(),
            _ when this == SyncStatusOutOfSync => onSyncStatusOutOfSync(),
            _ when this == SyncStatusUnknown => onSyncStatusUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onSyncStatusUnspecified,
        Action onSyncStatusSynced,
        Action onSyncStatusOutOfSync,
        Action onSyncStatusUnknown,
        Action<string> otherwise)
    {
        if (this == SyncStatusUnspecified) onSyncStatusUnspecified();
        else if (this == SyncStatusSynced) onSyncStatusSynced();
        else if (this == SyncStatusOutOfSync) onSyncStatusOutOfSync();
        else if (this == SyncStatusUnknown) onSyncStatusUnknown();
        else otherwise(Value);
    }
}
