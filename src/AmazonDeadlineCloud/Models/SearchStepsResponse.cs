using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record SearchStepsResponse
{
    /// <summary>
    /// The steps in the search.
    /// </summary>
    [JsonPropertyName("steps")]
    public required IReadOnlyList<StepSearchSummary> Steps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The next item offset for the search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextItemOffset")]
    public int? NextItemOffset { get; init; }

    /// <summary>
    /// The total number of results in the search.
    /// </summary>
    [JsonPropertyName("totalResults")]
    public required int TotalResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchStepsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Steps.ValueEquals(other.Steps)
            && NextItemOffset.ValueEquals(other.NextItemOffset)
            && TotalResults.ValueEquals(other.TotalResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Steps);
        hash.AddValue(NextItemOffset);
        hash.AddValue(TotalResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
