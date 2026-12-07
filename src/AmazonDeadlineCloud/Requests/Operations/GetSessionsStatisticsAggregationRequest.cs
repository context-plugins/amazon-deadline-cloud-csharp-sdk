namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the GetSessionsStatisticsAggregation operation.
/// </summary>
public sealed record GetSessionsStatisticsAggregationRequest
{
    /// <summary>
    /// The identifier of the farm to include in the statistics. This should be the same as the farm ID used in the call to the StartSessionsStatisticsAggregation operation.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The identifier returned by the StartSessionsStatisticsAggregation operation that identifies the aggregated statistics.
    /// </summary>
    public required string AggregationId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
