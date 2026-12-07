using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record BatchUpdateJobItem
{
    /// <summary>
    /// The farm ID of the job to update.
    /// </summary>
    [JsonPropertyName("farmId")]
    public required string FarmId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue ID of the job to update.
    /// </summary>
    [JsonPropertyName("queueId")]
    public required string QueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job ID of the job to update.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The task status to update the job's tasks to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetTaskRunStatus")]
    public TargetTaskRunStatusBatchUpdateJobItem? TargetTaskRunStatus { get; init; }

    /// <summary>
    /// The job priority to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// The number of task failures before the job stops running and is marked as FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxFailedTasksCount")]
    public int? MaxFailedTasksCount { get; init; }

    /// <summary>
    /// The maximum number of retries per failed tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxRetriesPerTask")]
    public int? MaxRetriesPerTask { get; init; }

    /// <summary>
    /// The status of a job in its lifecycle. When you change the status of the job to ARCHIVED, the job can't be scheduled or archived. An archived job and its steps and tasks are deleted after 120 days. The job can't be recovered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStatus")]
    public LifecycleStatusBatchUpdateJobItem? LifecycleStatus { get; init; }

    /// <summary>
    /// The maximum number of worker hosts that can concurrently process a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxWorkerCount")]
    public int? MaxWorkerCount { get; init; }

    /// <summary>
    /// The name of the job to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the job to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
