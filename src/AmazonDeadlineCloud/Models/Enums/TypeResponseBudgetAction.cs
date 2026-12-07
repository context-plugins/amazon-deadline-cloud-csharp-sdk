using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The action taken on the budget once scheduling stops.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeResponseBudgetAction>))]
public sealed class TypeResponseBudgetAction : OpenStringEnum<TypeResponseBudgetAction>
{
    private TypeResponseBudgetAction(string value) : base(value)
    {
    }

    public static readonly TypeResponseBudgetAction StopSchedulingAndCompleteTasks = new(
        "STOP_SCHEDULING_AND_COMPLETE_TASKS");

    public static readonly TypeResponseBudgetAction StopSchedulingAndCancelTasks = new(
        "STOP_SCHEDULING_AND_CANCEL_TASKS");

    public TResult Match<TResult>(Func<TResult> onStopSchedulingAndCompleteTasks,
        Func<TResult> onStopSchedulingAndCancelTasks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StopSchedulingAndCompleteTasks => onStopSchedulingAndCompleteTasks(),
            _ when this == StopSchedulingAndCancelTasks => onStopSchedulingAndCancelTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onStopSchedulingAndCompleteTasks,
        Action onStopSchedulingAndCancelTasks,
        Action<string> otherwise)
    {
        if (this == StopSchedulingAndCompleteTasks) onStopSchedulingAndCompleteTasks();
        else if (this == StopSchedulingAndCancelTasks) onStopSchedulingAndCancelTasks();
        else otherwise(Value);
    }
}
