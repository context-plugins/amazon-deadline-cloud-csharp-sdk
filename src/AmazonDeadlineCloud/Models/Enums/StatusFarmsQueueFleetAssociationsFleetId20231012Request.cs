using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status to update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFarmsQueueFleetAssociationsFleetId20231012Request>))]
public sealed class StatusFarmsQueueFleetAssociationsFleetId20231012Request : OpenStringEnum<StatusFarmsQueueFleetAssociationsFleetId20231012Request>
{
    private StatusFarmsQueueFleetAssociationsFleetId20231012Request(string value) : base(value)
    {
    }

    public static readonly StatusFarmsQueueFleetAssociationsFleetId20231012Request Active = new("ACTIVE");

    public static readonly StatusFarmsQueueFleetAssociationsFleetId20231012Request StopSchedulingAndCompleteTasks = new(
        "STOP_SCHEDULING_AND_COMPLETE_TASKS");

    public static readonly StatusFarmsQueueFleetAssociationsFleetId20231012Request StopSchedulingAndCancelTasks = new(
        "STOP_SCHEDULING_AND_CANCEL_TASKS");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onStopSchedulingAndCompleteTasks,
        Func<TResult> onStopSchedulingAndCancelTasks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == StopSchedulingAndCompleteTasks => onStopSchedulingAndCompleteTasks(),
            _ when this == StopSchedulingAndCancelTasks => onStopSchedulingAndCancelTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onStopSchedulingAndCompleteTasks,
        Action onStopSchedulingAndCancelTasks,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == StopSchedulingAndCompleteTasks) onStopSchedulingAndCompleteTasks();
        else if (this == StopSchedulingAndCancelTasks) onStopSchedulingAndCancelTasks();
        else otherwise(Value);
    }
}
