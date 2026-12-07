using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The task status to update the step's tasks to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request>))]
public sealed class TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request : OpenStringEnum<TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request>
{
    private TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request(string value) : base(value)
    {
    }

    public static readonly TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request Ready = new("READY");

    public static readonly TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request Failed = new("FAILED");

    public static readonly TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request Succeeded = new(
        "SUCCEEDED");

    public static readonly TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request Canceled = new("CANCELED");

    public static readonly TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request Suspended = new(
        "SUSPENDED");

    public static readonly TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request Pending = new("PENDING");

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
