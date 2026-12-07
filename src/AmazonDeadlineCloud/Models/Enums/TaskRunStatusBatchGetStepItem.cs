using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The task run status for the step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskRunStatusBatchGetStepItem>))]
public sealed class TaskRunStatusBatchGetStepItem : OpenStringEnum<TaskRunStatusBatchGetStepItem>
{
    private TaskRunStatusBatchGetStepItem(string value) : base(value)
    {
    }

    public static readonly TaskRunStatusBatchGetStepItem Pending = new("PENDING");

    public static readonly TaskRunStatusBatchGetStepItem Ready = new("READY");

    public static readonly TaskRunStatusBatchGetStepItem Assigned = new("ASSIGNED");

    public static readonly TaskRunStatusBatchGetStepItem Starting = new("STARTING");

    public static readonly TaskRunStatusBatchGetStepItem Scheduled = new("SCHEDULED");

    public static readonly TaskRunStatusBatchGetStepItem Interrupting = new("INTERRUPTING");

    public static readonly TaskRunStatusBatchGetStepItem Running = new("RUNNING");

    public static readonly TaskRunStatusBatchGetStepItem Suspended = new("SUSPENDED");

    public static readonly TaskRunStatusBatchGetStepItem Canceled = new("CANCELED");

    public static readonly TaskRunStatusBatchGetStepItem Failed = new("FAILED");

    public static readonly TaskRunStatusBatchGetStepItem Succeeded = new("SUCCEEDED");

    public static readonly TaskRunStatusBatchGetStepItem NotCompatible = new("NOT_COMPATIBLE");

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
