using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The default action to take on a queue if a budget isn't configured.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultBudgetActionFarmsQueues20231012Request>))]
public sealed class DefaultBudgetActionFarmsQueues20231012Request : OpenStringEnum<DefaultBudgetActionFarmsQueues20231012Request>
{
    private DefaultBudgetActionFarmsQueues20231012Request(string value) : base(value)
    {
    }

    public static readonly DefaultBudgetActionFarmsQueues20231012Request None = new("NONE");

    public static readonly DefaultBudgetActionFarmsQueues20231012Request StopSchedulingAndCompleteTasks = new(
        "STOP_SCHEDULING_AND_COMPLETE_TASKS");

    public static readonly DefaultBudgetActionFarmsQueues20231012Request StopSchedulingAndCancelTasks = new(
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
