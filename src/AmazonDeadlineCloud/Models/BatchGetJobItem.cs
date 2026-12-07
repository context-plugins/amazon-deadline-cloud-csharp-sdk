using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record BatchGetJobItem
{
    /// <summary>
    /// The farm ID of the job.
    /// </summary>
    [JsonPropertyName("farmId")]
    public required string FarmId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue ID of the job.
    /// </summary>
    [JsonPropertyName("queueId")]
    public required string QueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job ID.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the job.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The life cycle status of the job.
    /// </summary>
    [JsonPropertyName("lifecycleStatus")]
    public required LifecycleStatusAwsDeadlineCloudOperationsApi LifecycleStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A message that communicates the status of the life cycle.
    /// </summary>
    [JsonPropertyName("lifecycleStatusMessage")]
    public required string LifecycleStatusMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job priority.
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    /// <summary>
    /// The date and time the resource was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The user or system that created this resource.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the resource was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The user or system that updated this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The date and time the resource started running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The date and time the resource ended running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The task run status for the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRunStatus")]
    public TaskRunStatus? TaskRunStatus { get; init; }

    /// <summary>
    /// The task status to start with on the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetTaskRunStatus")]
    public TargetTaskRunStatusAwsDeadlineCloudOperationsApi? TargetTaskRunStatus { get; init; }

    /// <summary>
    /// The number of tasks for each run status for the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRunStatusCounts")]
    public IReadOnlyDictionary<string, int>? TaskRunStatusCounts
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of times that tasks failed and were retried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskFailureRetryCount")]
    public int? TaskFailureRetryCount { get; init; }

    /// <summary>
    /// The storage profile ID associated with the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageProfileId")]
    public string? StorageProfileId { get; init; }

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
    /// The parameters for the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, JobParameter>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    public Attachments? Attachments { get; init; }

    /// <summary>
    /// The description of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The maximum number of worker hosts that can concurrently process a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxWorkerCount")]
    public int? MaxWorkerCount { get; init; }

    /// <summary>
    /// The job ID for the source job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceJobId")]
    public string? SourceJobId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetJobItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FarmId.ValueEquals(other.FarmId)
            && QueueId.ValueEquals(other.QueueId)
            && JobId.ValueEquals(other.JobId)
            && Name.ValueEquals(other.Name)
            && LifecycleStatus.ValueEquals(other.LifecycleStatus)
            && LifecycleStatusMessage.ValueEquals(other.LifecycleStatusMessage)
            && Priority.ValueEquals(other.Priority)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && TaskRunStatus.ValueEquals(other.TaskRunStatus)
            && TargetTaskRunStatus.ValueEquals(other.TargetTaskRunStatus)
            && TaskRunStatusCounts.ValueEquals(other.TaskRunStatusCounts)
            && TaskFailureRetryCount.ValueEquals(other.TaskFailureRetryCount)
            && StorageProfileId.ValueEquals(other.StorageProfileId)
            && MaxFailedTasksCount.ValueEquals(other.MaxFailedTasksCount)
            && MaxRetriesPerTask.ValueEquals(other.MaxRetriesPerTask)
            && Parameters.ValueEquals(other.Parameters)
            && Attachments.ValueEquals(other.Attachments)
            && Description.ValueEquals(other.Description)
            && MaxWorkerCount.ValueEquals(other.MaxWorkerCount)
            && SourceJobId.ValueEquals(other.SourceJobId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FarmId);
        hash.AddValue(QueueId);
        hash.AddValue(JobId);
        hash.AddValue(Name);
        hash.AddValue(LifecycleStatus);
        hash.AddValue(LifecycleStatusMessage);
        hash.AddValue(Priority);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(TaskRunStatus);
        hash.AddValue(TargetTaskRunStatus);
        hash.AddValue(TaskRunStatusCounts);
        hash.AddValue(TaskFailureRetryCount);
        hash.AddValue(StorageProfileId);
        hash.AddValue(MaxFailedTasksCount);
        hash.AddValue(MaxRetriesPerTask);
        hash.AddValue(Parameters);
        hash.AddValue(Attachments);
        hash.AddValue(Description);
        hash.AddValue(MaxWorkerCount);
        hash.AddValue(SourceJobId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
