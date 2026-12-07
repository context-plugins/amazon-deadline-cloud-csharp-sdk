using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueuesJobsJobIdStepsStepId20231012Request
{
    /// <summary>
    /// The task status to update the step's tasks to.
    /// </summary>
    [JsonPropertyName("targetTaskRunStatus")]
    public required TargetTaskRunStatusFarmsQueuesJobsJobIdStepsStepId20231012Request TargetTaskRunStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
