using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record SessionActionSummary
{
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
    /// The Linux timestamp of the last date and time that the session action was updated.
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
    /// The list of manifest properties that describe file attachments for the task run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manifests")]
    public IReadOnlyList<TaskRunManifestPropertiesResponse>? Manifests { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("definition")]
    public required SessionActionDefinitionSummary Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionActionSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionActionId.ValueEquals(other.SessionActionId)
            && Status.ValueEquals(other.Status)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && WorkerUpdatedAt.ValueEquals(other.WorkerUpdatedAt)
            && ProgressPercent.ValueEquals(other.ProgressPercent)
            && Manifests.ValueEquals(other.Manifests)
            && Definition.ValueEquals(other.Definition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionActionId);
        hash.AddValue(Status);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(WorkerUpdatedAt);
        hash.AddValue(ProgressPercent);
        hash.AddValue(Manifests);
        hash.AddValue(Definition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
