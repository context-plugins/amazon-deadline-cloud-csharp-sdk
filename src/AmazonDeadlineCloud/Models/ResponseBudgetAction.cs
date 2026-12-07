using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record ResponseBudgetAction
{
    /// <summary>
    /// The action taken on the budget once scheduling stops.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeResponseBudgetAction Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The percentage threshold for the budget.
    /// </summary>
    [JsonPropertyName("thresholdPercentage")]
    public required double ThresholdPercentage { get; init; }

    /// <summary>
    /// The budget action description. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
