using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record JobSearchSummary
{
    /// <summary>
    /// The job ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobId")]
    public string? JobId { get; init; }

    /// <summary>
    /// The queue ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queueId")]
    public string? QueueId { get; init; }

    /// <summary>
    /// The job name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The life cycle status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStatus")]
    public LifecycleStatusJobSummary? LifecycleStatus { get; init; }

    /// <summary>
    /// The life cycle status message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStatusMessage")]
    public string? LifecycleStatusMessage { get; init; }

    /// <summary>
    /// The task run status for the job. PENDING–pending and waiting for resources. READY–ready to be processed. ASSIGNED–assigned and will run next on a worker. SCHEDULED–scheduled to be run on a worker. INTERRUPTING–being interrupted. RUNNING–running on a worker. SUSPENDED–the task is suspended. CANCELED–the task has been canceled. FAILED–the task has failed. SUCCEEDED–the task has succeeded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRunStatus")]
    public TaskRunStatusJobSummary? TaskRunStatus { get; init; }

    /// <summary>
    /// The task status to update the job's tasks to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetTaskRunStatus")]
    public TargetTaskRunStatusVariantDhwgbs? TargetTaskRunStatus { get; init; }

    /// <summary>
    /// The number of tasks running on the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRunStatusCounts")]
    public IReadOnlyDictionary<string, int>? TaskRunStatusCounts
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The total number of times tasks from the job failed and were retried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskFailureRetryCount")]
    public int? TaskFailureRetryCount { get; init; }

    /// <summary>
    /// The job priority.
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
    /// The maximum number of retries for a job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxRetriesPerTask")]
    public int? MaxRetriesPerTask { get; init; }

    /// <summary>
    /// The user or system that created this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The date and time the resource was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The date and time the resource ended running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The date and time the resource started running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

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
    /// The job parameters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobParameters")]
    public IReadOnlyDictionary<string, JobParameter>? JobParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The maximum number of worker hosts that can concurrently process a job. When the maxWorkerCount is reached, no more workers will be assigned to process the job, even if the fleets assigned to the job's queue has available workers. You can't set the maxWorkerCount to 0. If you set it to -1, there is no maximum number of workers. If you don't specify the maxWorkerCount, the default is -1.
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

    public virtual bool Equals(JobSearchSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JobId.ValueEquals(other.JobId)
            && QueueId.ValueEquals(other.QueueId)
            && Name.ValueEquals(other.Name)
            && LifecycleStatus.ValueEquals(other.LifecycleStatus)
            && LifecycleStatusMessage.ValueEquals(other.LifecycleStatusMessage)
            && TaskRunStatus.ValueEquals(other.TaskRunStatus)
            && TargetTaskRunStatus.ValueEquals(other.TargetTaskRunStatus)
            && TaskRunStatusCounts.ValueEquals(other.TaskRunStatusCounts)
            && TaskFailureRetryCount.ValueEquals(other.TaskFailureRetryCount)
            && Priority.ValueEquals(other.Priority)
            && MaxFailedTasksCount.ValueEquals(other.MaxFailedTasksCount)
            && MaxRetriesPerTask.ValueEquals(other.MaxRetriesPerTask)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && JobParameters.ValueEquals(other.JobParameters)
            && MaxWorkerCount.ValueEquals(other.MaxWorkerCount)
            && SourceJobId.ValueEquals(other.SourceJobId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JobId);
        hash.AddValue(QueueId);
        hash.AddValue(Name);
        hash.AddValue(LifecycleStatus);
        hash.AddValue(LifecycleStatusMessage);
        hash.AddValue(TaskRunStatus);
        hash.AddValue(TargetTaskRunStatus);
        hash.AddValue(TaskRunStatusCounts);
        hash.AddValue(TaskFailureRetryCount);
        hash.AddValue(Priority);
        hash.AddValue(MaxFailedTasksCount);
        hash.AddValue(MaxRetriesPerTask);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(JobParameters);
        hash.AddValue(MaxWorkerCount);
        hash.AddValue(SourceJobId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
