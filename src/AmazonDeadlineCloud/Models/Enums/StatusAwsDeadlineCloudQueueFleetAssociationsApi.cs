using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the queue-fleet association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDeadlineCloudQueueFleetAssociationsApi>))]
public sealed class StatusAwsDeadlineCloudQueueFleetAssociationsApi : OpenStringEnum<StatusAwsDeadlineCloudQueueFleetAssociationsApi>
{
    private StatusAwsDeadlineCloudQueueFleetAssociationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDeadlineCloudQueueFleetAssociationsApi Active = new("ACTIVE");

    public static readonly StatusAwsDeadlineCloudQueueFleetAssociationsApi StopSchedulingAndCompleteTasks = new(
        "STOP_SCHEDULING_AND_COMPLETE_TASKS");

    public static readonly StatusAwsDeadlineCloudQueueFleetAssociationsApi StopSchedulingAndCancelTasks = new(
        "STOP_SCHEDULING_AND_CANCEL_TASKS");

    public static readonly StatusAwsDeadlineCloudQueueFleetAssociationsApi Stopped = new("STOPPED");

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
