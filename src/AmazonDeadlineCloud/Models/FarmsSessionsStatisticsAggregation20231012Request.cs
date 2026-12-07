using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsSessionsStatisticsAggregation20231012Request
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("resourceIds")]
    public required SessionsStatisticsResources ResourceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Linux timestamp of the date and time that the statistics start.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The Linux timestamp of the date and time that the statistics end.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required DateTimeOffset EndTime { get; init; }

    /// <summary>
    /// The time zone to use for the statistics. Use UTC notation such as "UTC+8."
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The period to aggregate the statistics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period")]
    public Period? Period { get; init; }

    /// <summary>
    /// The field to use to group the statistics.
    /// </summary>
    [JsonPropertyName("groupBy")]
    public required IReadOnlyList<GroupBy> GroupBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One to four statistics to return.
    /// </summary>
    [JsonPropertyName("statistics")]
    public required IReadOnlyList<StatisticsFarmsSessionsStatisticsAggregation20231012Request> Statistics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsSessionsStatisticsAggregation20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIds.ValueEquals(other.ResourceIds)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Timezone.ValueEquals(other.Timezone)
            && Period.ValueEquals(other.Period)
            && GroupBy.ValueEquals(other.GroupBy)
            && Statistics.ValueEquals(other.Statistics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIds);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Timezone);
        hash.AddValue(Period);
        hash.AddValue(GroupBy);
        hash.AddValue(Statistics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
