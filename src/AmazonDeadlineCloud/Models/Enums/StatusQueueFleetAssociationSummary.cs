using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of task scheduling in the queue-fleet association. ACTIVE–Association is active. STOP_SCHEDULING_AND_COMPLETE_TASKS–Association has stopped scheduling new tasks and is completing current tasks. STOP_SCHEDULING_AND_CANCEL_TASKS–Association has stopped scheduling new tasks and is canceling current tasks. STOPPED–Association has been stopped.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusQueueFleetAssociationSummary>))]
public sealed class StatusQueueFleetAssociationSummary : OpenStringEnum<StatusQueueFleetAssociationSummary>
{
    private StatusQueueFleetAssociationSummary(string value) : base(value)
    {
    }

    public static readonly StatusQueueFleetAssociationSummary Active = new("ACTIVE");

    public static readonly StatusQueueFleetAssociationSummary StopSchedulingAndCompleteTasks = new(
        "STOP_SCHEDULING_AND_COMPLETE_TASKS");

    public static readonly StatusQueueFleetAssociationSummary StopSchedulingAndCancelTasks = new(
        "STOP_SCHEDULING_AND_CANCEL_TASKS");

    public static readonly StatusQueueFleetAssociationSummary Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onStopSchedulingAndCompleteTasks,
        Func<TResult> onStopSchedulingAndCancelTasks,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == StopSchedulingAndCompleteTasks => onStopSchedulingAndCompleteTasks(),
            _ when this == StopSchedulingAndCancelTasks => onStopSchedulingAndCancelTasks(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onStopSchedulingAndCompleteTasks,
        Action onStopSchedulingAndCancelTasks,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == StopSchedulingAndCompleteTasks) onStopSchedulingAndCompleteTasks();
        else if (this == StopSchedulingAndCancelTasks) onStopSchedulingAndCancelTasks();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
