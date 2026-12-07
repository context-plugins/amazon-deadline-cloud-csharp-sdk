using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record Ec2EbsVolume
{
    /// <summary>
    /// The EBS volume size in GiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sizeGiB")]
    public int? SizeGiB { get; init; }

    /// <summary>
    /// The IOPS per volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// The throughput per volume in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("throughputMiB")]
    public int? ThroughputMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
