using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The task status to start with on the step.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTaskRunStatusBatchGetStepItem>))]
public sealed class TargetTaskRunStatusBatchGetStepItem : OpenStringEnum<TargetTaskRunStatusBatchGetStepItem>
{
    private TargetTaskRunStatusBatchGetStepItem(string value) : base(value)
    {
    }

    public static readonly TargetTaskRunStatusBatchGetStepItem Ready = new("READY");

    public static readonly TargetTaskRunStatusBatchGetStepItem Failed = new("FAILED");

    public static readonly TargetTaskRunStatusBatchGetStepItem Succeeded = new("SUCCEEDED");

    public static readonly TargetTaskRunStatusBatchGetStepItem Canceled = new("CANCELED");

    public static readonly TargetTaskRunStatusBatchGetStepItem Suspended = new("SUSPENDED");

    public static readonly TargetTaskRunStatusBatchGetStepItem Pending = new("PENDING");

    public TResult Match<TResult>(Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<TResult> onCanceled,
        Func<TResult> onSuspended,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Canceled => onCanceled(),
            _ when this == Suspended => onSuspended(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onReady,
        Action onFailed,
        Action onSucceeded,
        Action onCanceled,
        Action onSuspended,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else if (this == Canceled) onCanceled();
        else if (this == Suspended) onSuspended();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
