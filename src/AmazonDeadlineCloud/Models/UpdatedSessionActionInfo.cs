using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record UpdatedSessionActionInfo
{
    /// <summary>
    /// The status of the session upon completion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completedStatus")]
    public CompletedStatus? CompletedStatus { get; init; }

    /// <summary>
    /// The process exit code. The default Deadline Cloud worker agent converts unsigned 32-bit exit codes to signed 32-bit exit codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("processExitCode")]
    public int? ProcessExitCode { get; init; }

    /// <summary>
    /// A message to indicate the progress of the updated session action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressMessage")]
    public string? ProgressMessage { get; init; }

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
    /// The updated time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The percentage completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progressPercent")]
    public double? ProgressPercent { get; init; }

    /// <summary>
    /// A list of output manifest properties reported by the worker agent, with each entry corresponding to a manifest property in the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manifests")]
    public IReadOnlyList<TaskRunManifestPropertiesRequest>? Manifests { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdatedSessionActionInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompletedStatus.ValueEquals(other.CompletedStatus)
            && ProcessExitCode.ValueEquals(other.ProcessExitCode)
            && ProgressMessage.ValueEquals(other.ProgressMessage)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ProgressPercent.ValueEquals(other.ProgressPercent)
            && Manifests.ValueEquals(other.Manifests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompletedStatus);
        hash.AddValue(ProcessExitCode);
        hash.AddValue(ProgressMessage);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ProgressPercent);
        hash.AddValue(Manifests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
