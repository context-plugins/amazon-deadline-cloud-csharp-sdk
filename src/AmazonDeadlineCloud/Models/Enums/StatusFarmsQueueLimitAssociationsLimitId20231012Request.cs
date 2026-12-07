using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// Sets the status of the limit. You can mark the limit active, or you can stop usage of the limit and either complete existing tasks or cancel any existing tasks immediately.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFarmsQueueLimitAssociationsLimitId20231012Request>))]
public sealed class StatusFarmsQueueLimitAssociationsLimitId20231012Request : OpenStringEnum<StatusFarmsQueueLimitAssociationsLimitId20231012Request>
{
    private StatusFarmsQueueLimitAssociationsLimitId20231012Request(string value) : base(value)
    {
    }

    public static readonly StatusFarmsQueueLimitAssociationsLimitId20231012Request Active = new("ACTIVE");

    public static readonly StatusFarmsQueueLimitAssociationsLimitId20231012Request StopLimitUsageAndCompleteTasks = new(
        "STOP_LIMIT_USAGE_AND_COMPLETE_TASKS");

    public static readonly StatusFarmsQueueLimitAssociationsLimitId20231012Request StopLimitUsageAndCancelTasks = new(
        "STOP_LIMIT_USAGE_AND_CANCEL_TASKS");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onStopLimitUsageAndCompleteTasks,
        Func<TResult> onStopLimitUsageAndCancelTasks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == StopLimitUsageAndCompleteTasks => onStopLimitUsageAndCompleteTasks(),
            _ when this == StopLimitUsageAndCancelTasks => onStopLimitUsageAndCancelTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onStopLimitUsageAndCompleteTasks,
        Action onStopLimitUsageAndCancelTasks,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == StopLimitUsageAndCompleteTasks) onStopLimitUsageAndCompleteTasks();
        else if (this == StopLimitUsageAndCancelTasks) onStopLimitUsageAndCancelTasks();
        else otherwise(Value);
    }
}
