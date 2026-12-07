namespace AmazonDeadlineCloud.Requests.QueueLimitAssociations;

/// <summary>
/// The inputs of the ListQueueLimitAssociations operation.
/// </summary>
public sealed record ListQueueLimitAssociationsRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the limits and associations.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of associations to return in each page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Specifies that the operation should return only the queue limit associations for the specified queue. If you specify both the queueId and the limitId, only the specified limit is returned if it exists.
    /// </summary>
    public string? QueueId { get; init; }

    /// <summary>
    /// Specifies that the operation should return only the queue limit associations for the specified limit. If you specify both the queueId and the limitId, only the specified limit is returned if it exists.
    /// </summary>
    public string? LimitId { get; init; }
}
