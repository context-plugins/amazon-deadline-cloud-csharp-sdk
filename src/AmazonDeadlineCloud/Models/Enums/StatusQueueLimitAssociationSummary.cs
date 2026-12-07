using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of task scheduling in the queue-limit association. ACTIVE - Association is active. STOP_LIMIT_USAGE_AND_COMPLETE_TASKS - Association has stopped scheduling new tasks and is completing current tasks. STOP_LIMIT_USAGE_AND_CANCEL_TASKS - Association has stopped scheduling new tasks and is canceling current tasks. STOPPED - Association has been stopped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusQueueLimitAssociationSummary>))]
public sealed class StatusQueueLimitAssociationSummary : OpenStringEnum<StatusQueueLimitAssociationSummary>
{
    private StatusQueueLimitAssociationSummary(string value) : base(value)
    {
    }

    public static readonly StatusQueueLimitAssociationSummary Active = new("ACTIVE");

    public static readonly StatusQueueLimitAssociationSummary StopLimitUsageAndCompleteTasks = new(
        "STOP_LIMIT_USAGE_AND_COMPLETE_TASKS");

    public static readonly StatusQueueLimitAssociationSummary StopLimitUsageAndCancelTasks = new(
        "STOP_LIMIT_USAGE_AND_CANCEL_TASKS");

    public static readonly StatusQueueLimitAssociationSummary Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onStopLimitUsageAndCompleteTasks,
        Func<TResult> onStopLimitUsageAndCancelTasks,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == StopLimitUsageAndCompleteTasks => onStopLimitUsageAndCompleteTasks(),
            _ when this == StopLimitUsageAndCancelTasks => onStopLimitUsageAndCancelTasks(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onStopLimitUsageAndCompleteTasks,
        Action onStopLimitUsageAndCancelTasks,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == StopLimitUsageAndCompleteTasks) onStopLimitUsageAndCompleteTasks();
        else if (this == StopLimitUsageAndCancelTasks) onStopLimitUsageAndCancelTasks();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
