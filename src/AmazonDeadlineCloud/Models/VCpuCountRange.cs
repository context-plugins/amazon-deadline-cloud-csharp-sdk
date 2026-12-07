using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record VCpuCountRange
{
    /// <summary>
    /// The minimum amount of vCPU.
    /// </summary>
    [JsonPropertyName("min")]
    public required int Min { get; init; }

    /// <summary>
    /// The maximum amount of vCPU.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public int? Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
