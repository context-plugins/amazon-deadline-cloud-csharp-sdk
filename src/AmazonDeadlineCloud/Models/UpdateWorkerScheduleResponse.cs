using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record UpdateWorkerScheduleResponse
{
    /// <summary>
    /// The assigned sessions to update.
    /// </summary>
    [JsonPropertyName("assignedSessions")]
    public required IReadOnlyDictionary<string, AssignedSession> AssignedSessions
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The session actions associated with the worker schedule to cancel.
    /// </summary>
    [JsonPropertyName("cancelSessionActions")]
    public required IReadOnlyDictionary<string, JsonElement> CancelSessionActions
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The status to update the worker to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("desiredWorkerStatus")]
    public DesiredWorkerStatus? DesiredWorkerStatus { get; init; }

    /// <summary>
    /// Updates the time interval (in seconds) for the schedule.
    /// </summary>
    [JsonPropertyName("updateIntervalSeconds")]
    public required int UpdateIntervalSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateWorkerScheduleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssignedSessions.ValueEquals(other.AssignedSessions)
            && CancelSessionActions.ValueEquals(other.CancelSessionActions)
            && DesiredWorkerStatus.ValueEquals(other.DesiredWorkerStatus)
            && UpdateIntervalSeconds.ValueEquals(other.UpdateIntervalSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssignedSessions);
        hash.AddValue(CancelSessionActions);
        hash.AddValue(DesiredWorkerStatus);
        hash.AddValue(UpdateIntervalSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
