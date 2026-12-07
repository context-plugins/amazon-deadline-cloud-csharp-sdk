namespace AmazonDeadlineCloud.Requests.QueueFleetAssociations;

/// <summary>
/// The inputs of the ListQueueFleetAssociations operation.
/// </summary>
public sealed record ListQueueFleetAssociationsRequest
{
    /// <summary>
    /// The farm ID for the queue-fleet association list.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The queue ID for the queue-fleet association list.
    /// </summary>
    public string? QueueId { get; init; }

    /// <summary>
    /// The fleet ID for the queue-fleet association list.
    /// </summary>
    public string? FleetId { get; init; }
}
