using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The run status of the task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RunStatusTaskSummary>))]
public sealed class RunStatusTaskSummary : OpenStringEnum<RunStatusTaskSummary>
{
    private RunStatusTaskSummary(string value) : base(value)
    {
    }

    public static readonly RunStatusTaskSummary Pending = new("PENDING");

    public static readonly RunStatusTaskSummary Ready = new("READY");

    public static readonly RunStatusTaskSummary Assigned = new("ASSIGNED");

    public static readonly RunStatusTaskSummary Starting = new("STARTING");

    public static readonly RunStatusTaskSummary Scheduled = new("SCHEDULED");

    public static readonly RunStatusTaskSummary Interrupting = new("INTERRUPTING");

    public static readonly RunStatusTaskSummary Running = new("RUNNING");

    public static readonly RunStatusTaskSummary Suspended = new("SUSPENDED");

    public static readonly RunStatusTaskSummary Canceled = new("CANCELED");

    public static readonly RunStatusTaskSummary Failed = new("FAILED");

    public static readonly RunStatusTaskSummary Succeeded = new("SUCCEEDED");

    public static readonly RunStatusTaskSummary NotCompatible = new("NOT_COMPATIBLE");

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
