using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record BatchGetStepItem
{
    /// <summary>
    /// The farm ID of the step.
    /// </summary>
    [JsonPropertyName("farmId")]
    public required string FarmId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue ID of the step.
    /// </summary>
    [JsonPropertyName("queueId")]
    public required string QueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job ID of the step.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The step ID.
    /// </summary>
    [JsonPropertyName("stepId")]
    public required string StepId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the step.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The life cycle status of the step.
    /// </summary>
    [JsonPropertyName("lifecycleStatus")]
    public required LifecycleStatusBatchGetStepItem LifecycleStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A message that communicates the status of the life cycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lifecycleStatusMessage")]
    public string? LifecycleStatusMessage { get; init; }

    /// <summary>
    /// The task run status for the step.
    /// </summary>
    [JsonPropertyName("taskRunStatus")]
    public required TaskRunStatusBatchGetStepItem TaskRunStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of tasks for each run status for the step.
    /// </summary>
    [JsonPropertyName("taskRunStatusCounts")]
    public required IReadOnlyDictionary<string, int> TaskRunStatusCounts
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of times that tasks failed and were retried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskFailureRetryCount")]
    public int? TaskFailureRetryCount { get; init; }

    /// <summary>
    /// The task status to start with on the step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetTaskRunStatus")]
    public TargetTaskRunStatusBatchGetStepItem? TargetTaskRunStatus { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dependencyCounts")]
    public DependencyCounts? DependencyCounts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredCapabilities")]
    public StepRequiredCapabilities? RequiredCapabilities { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterSpace")]
    public ParameterSpace? ParameterSpace { get; init; }

    /// <summary>
    /// The description of the step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetStepItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FarmId.ValueEquals(other.FarmId)
            && QueueId.ValueEquals(other.QueueId)
            && JobId.ValueEquals(other.JobId)
            && StepId.ValueEquals(other.StepId)
            && Name.ValueEquals(other.Name)
            && LifecycleStatus.ValueEquals(other.LifecycleStatus)
            && LifecycleStatusMessage.ValueEquals(other.LifecycleStatusMessage)
            && TaskRunStatus.ValueEquals(other.TaskRunStatus)
            && TaskRunStatusCounts.ValueEquals(other.TaskRunStatusCounts)
            && TaskFailureRetryCount.ValueEquals(other.TaskFailureRetryCount)
            && TargetTaskRunStatus.ValueEquals(other.TargetTaskRunStatus)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && DependencyCounts.ValueEquals(other.DependencyCounts)
            && RequiredCapabilities.ValueEquals(other.RequiredCapabilities)
            && ParameterSpace.ValueEquals(other.ParameterSpace)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FarmId);
        hash.AddValue(QueueId);
        hash.AddValue(JobId);
        hash.AddValue(StepId);
        hash.AddValue(Name);
        hash.AddValue(LifecycleStatus);
        hash.AddValue(LifecycleStatusMessage);
        hash.AddValue(TaskRunStatus);
        hash.AddValue(TaskRunStatusCounts);
        hash.AddValue(TaskFailureRetryCount);
        hash.AddValue(TargetTaskRunStatus);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(DependencyCounts);
        hash.AddValue(RequiredCapabilities);
        hash.AddValue(ParameterSpace);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
