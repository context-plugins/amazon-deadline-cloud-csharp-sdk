using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The reason the queue was blocked.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BlockedReason>))]
public sealed class BlockedReason : OpenStringEnum<BlockedReason>
{
    private BlockedReason(string value) : base(value)
    {
    }

    public static readonly BlockedReason NoBudgetConfigured = new("NO_BUDGET_CONFIGURED");

    public static readonly BlockedReason BudgetThresholdReached = new("BUDGET_THRESHOLD_REACHED");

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
