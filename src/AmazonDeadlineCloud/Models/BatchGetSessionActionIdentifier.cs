using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record BatchGetSessionActionIdentifier
{
    /// <summary>
    /// The farm ID of the session action.
    /// </summary>
    [JsonPropertyName("farmId")]
    public required string FarmId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue ID of the session action.
    /// </summary>
    [JsonPropertyName("queueId")]
    public required string QueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job ID of the session action.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The session action ID.
    /// </summary>
    [JsonPropertyName("sessionActionId")]
    public required string SessionActionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
