namespace AmazonDeadlineCloud.Requests.Sessions;

/// <summary>
/// The inputs of the ListSessions operation.
/// </summary>
public sealed record ListSessionsRequest
{
    /// <summary>
    /// The farm ID for the list of sessions.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the list of sessions
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID for the list of sessions.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
