using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record WorkerSessionSummary
{
    /// <summary>
    /// The session ID for the session action.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue ID for the queue associated to the worker.
    /// </summary>
    [JsonPropertyName("queueId")]
    public required string QueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job ID for the job associated with the worker's session.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the resource started running.
    /// </summary>
    [JsonPropertyName("startedAt")]
    public required DateTimeOffset StartedAt { get; init; }

    /// <summary>
    /// The life cycle status for the worker's session.
    /// </summary>
    [JsonPropertyName("lifecycleStatus")]
    public required LifecycleStatusWorkerSessionSummary LifecycleStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the resource ended running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The life cycle status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetLifecycleStatus")]
    public TargetLifecycleStatusWorkerSessionSummary? TargetLifecycleStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
