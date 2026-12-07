namespace AmazonDeadlineCloud.Requests.Workers;

/// <summary>
/// The inputs of the ListWorkers operation.
/// </summary>
public sealed record ListWorkersRequest
{
    /// <summary>
    /// The farm ID connected to the workers.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the workers.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
