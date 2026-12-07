namespace AmazonDeadlineCloud.Requests.Jobs;

/// <summary>
/// The inputs of the ListJobs operation.
/// </summary>
public sealed record ListJobsRequest
{
    /// <summary>
    /// The farm ID for the jobs.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the job.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The principal ID of the members on the jobs.
    /// </summary>
    public string? PrincipalId { get; init; }
}
