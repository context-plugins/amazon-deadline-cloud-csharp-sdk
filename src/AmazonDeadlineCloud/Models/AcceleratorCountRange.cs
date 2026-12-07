using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record AcceleratorCountRange
{
    /// <summary>
    /// The minimum number of GPU accelerators in the worker host.
    /// </summary>
    [JsonPropertyName("min")]
    public required int Min { get; init; }

    /// <summary>
    /// The maximum number of GPU accelerators in the worker host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
