using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The current status of the limit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsDeadlineCloudQueueLimitAssociationsApi>))]
public sealed class StatusAwsDeadlineCloudQueueLimitAssociationsApi : OpenStringEnum<StatusAwsDeadlineCloudQueueLimitAssociationsApi>
{
    private StatusAwsDeadlineCloudQueueLimitAssociationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsDeadlineCloudQueueLimitAssociationsApi Active = new("ACTIVE");

    public static readonly StatusAwsDeadlineCloudQueueLimitAssociationsApi StopLimitUsageAndCompleteTasks = new(
        "STOP_LIMIT_USAGE_AND_COMPLETE_TASKS");

    public static readonly StatusAwsDeadlineCloudQueueLimitAssociationsApi StopLimitUsageAndCancelTasks = new(
        "STOP_LIMIT_USAGE_AND_CANCEL_TASKS");

    public static readonly StatusAwsDeadlineCloudQueueLimitAssociationsApi Stopped = new("STOPPED");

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
