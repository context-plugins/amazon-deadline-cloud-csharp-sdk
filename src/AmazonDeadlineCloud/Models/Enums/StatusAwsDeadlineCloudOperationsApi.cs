using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the session action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDeadlineCloudOperationsApi>))]
public sealed class StatusAwsDeadlineCloudOperationsApi : OpenStringEnum<StatusAwsDeadlineCloudOperationsApi>
{
    private StatusAwsDeadlineCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDeadlineCloudOperationsApi Assigned = new("ASSIGNED");

    public static readonly StatusAwsDeadlineCloudOperationsApi Running = new("RUNNING");

    public static readonly StatusAwsDeadlineCloudOperationsApi Canceling = new("CANCELING");

    public static readonly StatusAwsDeadlineCloudOperationsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAwsDeadlineCloudOperationsApi Failed = new("FAILED");

    public static readonly StatusAwsDeadlineCloudOperationsApi Interrupted = new("INTERRUPTED");

    public static readonly StatusAwsDeadlineCloudOperationsApi Canceled = new("CANCELED");

    public static readonly StatusAwsDeadlineCloudOperationsApi NeverAttempted = new("NEVER_ATTEMPTED");

    public static readonly StatusAwsDeadlineCloudOperationsApi Scheduled = new("SCHEDULED");

    public static readonly StatusAwsDeadlineCloudOperationsApi Reclaiming = new("RECLAIMING");

    public static readonly StatusAwsDeadlineCloudOperationsApi Reclaimed = new("RECLAIMED");

    public TResult Match<TResult>(Func<TResult> onAssigned,
        Func<TResult> onRunning,
        Func<TResult> onCanceling,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onInterrupted,
        Func<TResult> onCanceled,
        Func<TResult> onNeverAttempted,
        Func<TResult> onScheduled,
        Func<TResult> onReclaiming,
        Func<TResult> onReclaimed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assigned => onAssigned(),
            _ when this == Running => onRunning(),
            _ when this == Canceling => onCanceling(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Interrupted => onInterrupted(),
            _ when this == Canceled => onCanceled(),
            _ when this == NeverAttempted => onNeverAttempted(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Reclaiming => onReclaiming(),
            _ when this == Reclaimed => onReclaimed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssigned,
        Action onRunning,
        Action onCanceling,
        Action onSucceeded,
        Action onFailed,
        Action onInterrupted,
        Action onCanceled,
        Action onNeverAttempted,
        Action onScheduled,
        Action onReclaiming,
        Action onReclaimed,
        Action<string> otherwise)
    {
        if (this == Assigned) onAssigned();
        else if (this == Running) onRunning();
        else if (this == Canceling) onCanceling();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Interrupted) onInterrupted();
        else if (this == Canceled) onCanceled();
        else if (this == NeverAttempted) onNeverAttempted();
        else if (this == Scheduled) onScheduled();
        else if (this == Reclaiming) onReclaiming();
        else if (this == Reclaimed) onReclaimed();
        else otherwise(Value);
    }
}
