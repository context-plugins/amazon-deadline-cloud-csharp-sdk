using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record QueueEnvironmentSummary
{
    /// <summary>
    /// The queue environment ID.
    /// </summary>
    [JsonPropertyName("queueEnvironmentId")]
    public required string QueueEnvironmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the queue environment.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue environment's priority.
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
