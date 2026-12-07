using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The run status for the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RunStatusAwsDeadlineCloudTasksApi>))]
public sealed class RunStatusAwsDeadlineCloudTasksApi : OpenStringEnum<RunStatusAwsDeadlineCloudTasksApi>
{
    private RunStatusAwsDeadlineCloudTasksApi(string value) : base(value)
    {
    }

    public static readonly RunStatusAwsDeadlineCloudTasksApi Pending = new("PENDING");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Ready = new("READY");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Assigned = new("ASSIGNED");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Starting = new("STARTING");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Scheduled = new("SCHEDULED");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Interrupting = new("INTERRUPTING");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Running = new("RUNNING");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Suspended = new("SUSPENDED");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Canceled = new("CANCELED");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Failed = new("FAILED");

    public static readonly RunStatusAwsDeadlineCloudTasksApi Succeeded = new("SUCCEEDED");

    public static readonly RunStatusAwsDeadlineCloudTasksApi NotCompatible = new("NOT_COMPATIBLE");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onReady,
        Func<TResult> onAssigned,
        Func<TResult> onStarting,
        Func<TResult> onScheduled,
        Func<TResult> onInterrupting,
        Func<TResult> onRunning,
        Func<TResult> onSuspended,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<TResult> onNotCompatible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Ready => onReady(),
            _ when this == Assigned => onAssigned(),
            _ when this == Starting => onStarting(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Interrupting => onInterrupting(),
            _ when this == Running => onRunning(),
            _ when this == Suspended => onSuspended(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == NotCompatible => onNotCompatible(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onReady,
        Action onAssigned,
        Action onStarting,
        Action onScheduled,
        Action onInterrupting,
        Action onRunning,
        Action onSuspended,
        Action onCanceled,
        Action onFailed,
        Action onSucceeded,
        Action onNotCompatible,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Ready) onReady();
        else if (this == Assigned) onAssigned();
        else if (this == Starting) onStarting();
        else if (this == Scheduled) onScheduled();
        else if (this == Interrupting) onInterrupting();
        else if (this == Running) onRunning();
        else if (this == Suspended) onSuspended();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else if (this == NotCompatible) onNotCompatible();
        else otherwise(Value);
    }
}
