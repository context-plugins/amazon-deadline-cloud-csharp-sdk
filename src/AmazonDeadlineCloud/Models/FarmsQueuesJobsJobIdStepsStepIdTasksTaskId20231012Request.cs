using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueuesJobsJobIdStepsStepIdTasksTaskId20231012Request
{
    /// <summary>
    /// The run status with which to start the task.
    /// </summary>
    [JsonPropertyName("targetRunStatus")]
    public required TargetRunStatus TargetRunStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
