namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the ListStepDependencies operation.
/// </summary>
public sealed record ListStepDependenciesRequest
{
    /// <summary>
    /// The farm ID for the step dependencies list.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the step dependencies list.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID for the step dependencies list.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The step ID to include on the list.
    /// </summary>
    public required string StepId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
