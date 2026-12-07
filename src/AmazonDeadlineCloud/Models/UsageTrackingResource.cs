using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record UsageTrackingResource
{
    /// <summary>
    /// The queue ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queueId")]
    public string? QueueId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
