namespace AmazonDeadlineCloud.Requests.Sessions;

/// <summary>
/// The inputs of the ListSessionsForWorker operation.
/// </summary>
public sealed record ListSessionsForWorkerRequest
{
    /// <summary>
    /// The farm ID for the session.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID for the session.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The worker ID for the session.
    /// </summary>
    public required string WorkerId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
