using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The reason the queue is blocked, if applicable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlockedReasonQueueSummary>))]
public sealed class BlockedReasonQueueSummary : OpenStringEnum<BlockedReasonQueueSummary>
{
    private BlockedReasonQueueSummary(string value) : base(value)
    {
    }

    public static readonly BlockedReasonQueueSummary NoBudgetConfigured = new("NO_BUDGET_CONFIGURED");

    public static readonly BlockedReasonQueueSummary BudgetThresholdReached = new("BUDGET_THRESHOLD_REACHED");

    public TResult Match<TResult>(Func<TResult> onNoBudgetConfigured,
        Func<TResult> onBudgetThresholdReached,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoBudgetConfigured => onNoBudgetConfigured(),
            _ when this == BudgetThresholdReached => onBudgetThresholdReached(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoBudgetConfigured, Action onBudgetThresholdReached, Action<string> otherwise)
    {
        if (this == NoBudgetConfigured) onNoBudgetConfigured();
        else if (this == BudgetThresholdReached) onBudgetThresholdReached();
        else otherwise(Value);
    }
}
