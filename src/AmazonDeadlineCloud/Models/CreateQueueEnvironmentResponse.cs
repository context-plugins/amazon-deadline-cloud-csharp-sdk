using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record CreateQueueEnvironmentResponse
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
