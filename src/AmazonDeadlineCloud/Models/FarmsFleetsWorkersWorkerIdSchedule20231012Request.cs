using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record FarmsFleetsWorkersWorkerIdSchedule20231012Request
{
    /// <summary>
    /// The session actions associated with the worker schedule to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedSessionActions")]
    public IReadOnlyDictionary<string, UpdatedSessionActionInfo>? UpdatedSessionActions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsFleetsWorkersWorkerIdSchedule20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UpdatedSessionActions.ValueEquals(other.UpdatedSessionActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UpdatedSessionActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
