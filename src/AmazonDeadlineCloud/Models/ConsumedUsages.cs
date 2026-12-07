using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record ConsumedUsages
{
    /// <summary>
    /// The amount of the budget consumed.
    /// </summary>
    [JsonPropertyName("approximateDollarUsage")]
    public required double ApproximateDollarUsage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
