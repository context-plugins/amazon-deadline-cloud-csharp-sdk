using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record BatchGetSessionActionItem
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

    /// <summary>
    /// The status of the session action.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsDeadlineCloudOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The date and time the resource was updated by a worker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerUpdatedAt")]
    public DateTimeOffset? WorkerUpdatedAt { get; init; }

    /// <summary>
    /// The completion percentage for the session action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressPercent")]
    public double? ProgressPercent { get; init; }

    /// <summary>
    /// The manifests for the session action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manifests")]
    public IReadOnlyList<TaskRunManifestPropertiesResponse>? Manifests { get; init; }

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
    /// The exit code to apply to the session action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processExitCode")]
    public int? ProcessExitCode { get; init; }

    /// <summary>
    /// The message that communicates the progress of the session action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressMessage")]
    public string? ProgressMessage { get; init; }

    /// <summary>
    /// The limits that were acquired for the session action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acquiredLimits")]
    public IReadOnlyList<AcquiredLimit>? AcquiredLimits { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("definition")]
    public required SessionActionDefinition Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetSessionActionItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FarmId.ValueEquals(other.FarmId)
            && QueueId.ValueEquals(other.QueueId)
            && JobId.ValueEquals(other.JobId)
            && SessionActionId.ValueEquals(other.SessionActionId)
            && Status.ValueEquals(other.Status)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && WorkerUpdatedAt.ValueEquals(other.WorkerUpdatedAt)
            && ProgressPercent.ValueEquals(other.ProgressPercent)
            && Manifests.ValueEquals(other.Manifests)
            && SessionId.ValueEquals(other.SessionId)
            && ProcessExitCode.ValueEquals(other.ProcessExitCode)
            && ProgressMessage.ValueEquals(other.ProgressMessage)
            && AcquiredLimits.ValueEquals(other.AcquiredLimits)
            && Definition.ValueEquals(other.Definition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FarmId);
        hash.AddValue(QueueId);
        hash.AddValue(JobId);
        hash.AddValue(SessionActionId);
        hash.AddValue(Status);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(WorkerUpdatedAt);
        hash.AddValue(ProgressPercent);
        hash.AddValue(Manifests);
        hash.AddValue(SessionId);
        hash.AddValue(ProcessExitCode);
        hash.AddValue(ProgressMessage);
        hash.AddValue(AcquiredLimits);
        hash.AddValue(Definition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
