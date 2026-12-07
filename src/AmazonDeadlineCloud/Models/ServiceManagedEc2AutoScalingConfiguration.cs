using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record ServiceManagedEc2AutoScalingConfiguration
{
    /// <summary>
    /// The number of idle workers maintained and ready to process incoming tasks. The default is 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("standbyWorkerCount")]
    public int? StandbyWorkerCount { get; init; }

    /// <summary>
    /// The number of seconds that a worker can remain idle before it is shut down. The default is 300 seconds (5 minutes).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerIdleDurationSeconds")]
    public int? WorkerIdleDurationSeconds { get; init; }

    /// <summary>
    /// The number of workers that can be added per minute to the fleet. The default is 10 workers per minute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleOutWorkersPerMinute")]
    public int? ScaleOutWorkersPerMinute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
