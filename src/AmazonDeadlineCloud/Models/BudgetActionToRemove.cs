using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record BudgetActionToRemove
{
    /// <summary>
    /// The type of budget action to remove.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeBudgetActionToRemove Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The percentage threshold for the budget action to remove.
    /// </summary>
    [JsonPropertyName("thresholdPercentage")]
    public required double ThresholdPercentage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
