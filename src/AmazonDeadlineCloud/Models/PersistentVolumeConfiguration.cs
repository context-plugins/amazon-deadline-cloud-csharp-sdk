using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record PersistentVolumeConfiguration
{
    /// <summary>
    /// The persistent volume size in GiB. The default is 250.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sizeGiB")]
    public int? SizeGiB { get; init; }

    /// <summary>
    /// The IOPS per persistent volume. The default is 3000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// The throughput per persistent volume in MiB. The default is 125.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("throughputMiB")]
    public int? ThroughputMiB { get; init; }

    /// <summary>
    /// The file system path where the persistent volume is mounted on the worker instance.
    /// </summary>
    [JsonPropertyName("mountPath")]
    public required string MountPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of hours a persistent volume can remain unused before it is deleted. The default is 12.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUsedTtlHours")]
    public int? LastUsedTtlHours { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
