namespace AmazonDeadlineCloud.Requests.Limits;

/// <summary>
/// The inputs of the ListLimits operation.
/// </summary>
public sealed record ListLimitsRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the limits.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of limits to return in each page of results.
    /// </summary>
    public int? MaxResults { get; init; }
}
