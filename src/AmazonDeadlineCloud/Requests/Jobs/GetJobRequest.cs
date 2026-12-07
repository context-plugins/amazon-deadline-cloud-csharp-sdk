namespace AmazonDeadlineCloud.Requests.Jobs;

/// <summary>
/// The inputs of the GetJob operation.
/// </summary>
public sealed record GetJobRequest
{
    /// <summary>
    /// The farm ID of the farm in the job.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID associated with the job.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID.
    /// </summary>
    public required string JobId { get; init; }
}
