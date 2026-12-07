using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record TaskSearchSummary
{
    /// <summary>
    /// The task ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    public string? TaskId { get; init; }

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
    /// The run status of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runStatus")]
    public RunStatus? RunStatus { get; init; }

    /// <summary>
    /// The run status that the task is being updated to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetRunStatus")]
    public TargetRunStatusAwsDeadlineCloudSearchApi? TargetRunStatus { get; init; }

    /// <summary>
    /// The parameters to search for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameters")]
    public IReadOnlyDictionary<string, TaskParameterValue>? Parameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of times that the task failed and was retried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureRetryCount")]
    public int? FailureRetryCount { get; init; }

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

    /// <summary>
    /// The latest session action ID for the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestSessionActionId")]
    public string? LatestSessionActionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskSearchSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskId.ValueEquals(other.TaskId)
            && StepId.ValueEquals(other.StepId)
            && JobId.ValueEquals(other.JobId)
            && QueueId.ValueEquals(other.QueueId)
            && RunStatus.ValueEquals(other.RunStatus)
            && TargetRunStatus.ValueEquals(other.TargetRunStatus)
            && Parameters.ValueEquals(other.Parameters)
            && FailureRetryCount.ValueEquals(other.FailureRetryCount)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && LatestSessionActionId.ValueEquals(other.LatestSessionActionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskId);
        hash.AddValue(StepId);
        hash.AddValue(JobId);
        hash.AddValue(QueueId);
        hash.AddValue(RunStatus);
        hash.AddValue(TargetRunStatus);
        hash.AddValue(Parameters);
        hash.AddValue(FailureRetryCount);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(LatestSessionActionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
