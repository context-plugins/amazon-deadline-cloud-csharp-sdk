using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The default action taken on a queue summary if a budget wasn't configured.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultBudgetActionQueueSummary>))]
public sealed class DefaultBudgetActionQueueSummary : OpenStringEnum<DefaultBudgetActionQueueSummary>
{
    private DefaultBudgetActionQueueSummary(string value) : base(value)
    {
    }

    public static readonly DefaultBudgetActionQueueSummary None = new("NONE");

    public static readonly DefaultBudgetActionQueueSummary StopSchedulingAndCompleteTasks = new(
        "STOP_SCHEDULING_AND_COMPLETE_TASKS");

    public static readonly DefaultBudgetActionQueueSummary StopSchedulingAndCancelTasks = new(
        "STOP_SCHEDULING_AND_CANCEL_TASKS");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onStopSchedulingAndCompleteTasks,
        Func<TResult> onStopSchedulingAndCancelTasks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == StopSchedulingAndCompleteTasks => onStopSchedulingAndCompleteTasks(),
            _ when this == StopSchedulingAndCancelTasks => onStopSchedulingAndCancelTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onStopSchedulingAndCompleteTasks,
        Action onStopSchedulingAndCancelTasks,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == StopSchedulingAndCompleteTasks) onStopSchedulingAndCompleteTasks();
        else if (this == StopSchedulingAndCancelTasks) onStopSchedulingAndCancelTasks();
        else otherwise(Value);
    }
}
