using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record BudgetActionToAdd
{
    /// <summary>
    /// The type of budget action to add.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The percentage threshold for the budget action to add.
    /// </summary>
    [JsonPropertyName("thresholdPercentage")]
    public required double ThresholdPercentage { get; init; }

    /// <summary>
    /// A description for the budget action to add. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
