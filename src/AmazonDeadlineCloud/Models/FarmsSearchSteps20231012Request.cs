using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record FarmsSearchSteps20231012Request
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterExpressions")]
    public SearchGroupedFilterExpressions? FilterExpressions { get; init; }

    /// <summary>
    /// The search terms for a resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortExpressions")]
    public IReadOnlyList<SearchSortExpression>? SortExpressions { get; init; }

    /// <summary>
    /// The offset for the search results.
    /// </summary>
    [JsonPropertyName("itemOffset")]
    public required int ItemOffset { get; init; }

    /// <summary>
    /// Specifies the number of results to return.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pageSize")]
    public int? PageSize { get; init; }

    /// <summary>
    /// The queue IDs in the step search.
    /// </summary>
    [JsonPropertyName("queueIds")]
    public required IReadOnlyList<string> QueueIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The job ID to use in the step search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobId")]
    public string? JobId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsSearchSteps20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FilterExpressions.ValueEquals(other.FilterExpressions)
            && SortExpressions.ValueEquals(other.SortExpressions)
            && ItemOffset.ValueEquals(other.ItemOffset)
            && PageSize.ValueEquals(other.PageSize)
            && QueueIds.ValueEquals(other.QueueIds)
            && JobId.ValueEquals(other.JobId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FilterExpressions);
        hash.AddValue(SortExpressions);
        hash.AddValue(ItemOffset);
        hash.AddValue(PageSize);
        hash.AddValue(QueueIds);
        hash.AddValue(JobId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
