using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The type of budget action to remove.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBudgetActionToRemove>))]
public sealed class TypeBudgetActionToRemove : OpenStringEnum<TypeBudgetActionToRemove>
{
    private TypeBudgetActionToRemove(string value) : base(value)
    {
    }

    public static readonly TypeBudgetActionToRemove StopSchedulingAndCompleteTasks = new(
        "STOP_SCHEDULING_AND_COMPLETE_TASKS");

    public static readonly TypeBudgetActionToRemove StopSchedulingAndCancelTasks = new(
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
