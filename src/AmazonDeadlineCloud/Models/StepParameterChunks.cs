using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record StepParameterChunks
{
    /// <summary>
    /// The number of tasks to combine into a single chunk by default.
    /// </summary>
    [JsonPropertyName("defaultTaskCount")]
    public required int DefaultTaskCount { get; init; }

    /// <summary>
    /// The number of seconds to aim for when forming chunks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetRuntimeSeconds")]
    public int? TargetRuntimeSeconds { get; init; }

    /// <summary>
    /// Specifies whether the chunked ranges must be contiguous or can have gaps between them.
    /// </summary>
    [JsonPropertyName("rangeConstraint")]
    public required RangeConstraint RangeConstraint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
