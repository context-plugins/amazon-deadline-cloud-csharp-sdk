using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record StepSearchSummary
{
    /// <summary>
    /// The step ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepId")]
    public string? StepId { get; init; }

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
    /// The step name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The life cycle status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStatus")]
    public LifecycleStatusStepSearchSummary? LifecycleStatus { get; init; }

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
    /// The total number of times tasks from the step failed and were retried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskFailureRetryCount")]
    public int? TaskFailureRetryCount { get; init; }

    /// <summary>
    /// The date and time the resource was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The user or system that created this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterSpace")]
    public ParameterSpace? ParameterSpace { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StepSearchSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StepId.ValueEquals(other.StepId)
            && JobId.ValueEquals(other.JobId)
            && QueueId.ValueEquals(other.QueueId)
            && Name.ValueEquals(other.Name)
            && LifecycleStatus.ValueEquals(other.LifecycleStatus)
            && LifecycleStatusMessage.ValueEquals(other.LifecycleStatusMessage)
            && TaskRunStatus.ValueEquals(other.TaskRunStatus)
            && TargetTaskRunStatus.ValueEquals(other.TargetTaskRunStatus)
            && TaskRunStatusCounts.ValueEquals(other.TaskRunStatusCounts)
            && TaskFailureRetryCount.ValueEquals(other.TaskFailureRetryCount)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && ParameterSpace.ValueEquals(other.ParameterSpace)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StepId);
        hash.AddValue(JobId);
        hash.AddValue(QueueId);
        hash.AddValue(Name);
        hash.AddValue(LifecycleStatus);
        hash.AddValue(LifecycleStatusMessage);
        hash.AddValue(TaskRunStatus);
        hash.AddValue(TargetTaskRunStatus);
        hash.AddValue(TaskRunStatusCounts);
        hash.AddValue(TaskFailureRetryCount);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(ParameterSpace);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
