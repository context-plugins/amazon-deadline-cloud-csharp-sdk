using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record AcceleratorTotalMemoryMiBRange
{
    /// <summary>
    /// The minimum amount of memory to use for the accelerator, measured in MiB.
    /// </summary>
    [JsonPropertyName("min")]
    public required int Min { get; init; }

    /// <summary>
    /// The maximum amount of memory to use for the accelerator, measured in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
