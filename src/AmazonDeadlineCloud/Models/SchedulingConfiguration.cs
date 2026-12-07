using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record SchedulingConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorityFifo")]
    public IReadOnlyDictionary<string, JsonElement>? PriorityFifo
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorityBalanced")]
    public PriorityBalancedSchedulingConfiguration? PriorityBalanced { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weightedBalanced")]
    public WeightedBalancedSchedulingConfiguration? WeightedBalanced { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SchedulingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PriorityFifo.ValueEquals(other.PriorityFifo)
            && PriorityBalanced.ValueEquals(other.PriorityBalanced)
            && WeightedBalanced.ValueEquals(other.WeightedBalanced)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PriorityFifo);
        hash.AddValue(PriorityBalanced);
        hash.AddValue(WeightedBalanced);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
