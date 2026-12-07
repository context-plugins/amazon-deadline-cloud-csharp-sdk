using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record MemoryMiBRange
{
    /// <summary>
    /// The minimum amount of memory (in MiB).
    /// </summary>
    [JsonPropertyName("min")]
    public required int Min { get; init; }

    /// <summary>
    /// The maximum amount of memory (in MiB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
