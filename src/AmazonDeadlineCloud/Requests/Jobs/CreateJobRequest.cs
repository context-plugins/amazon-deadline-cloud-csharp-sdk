using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Jobs;

/// <summary>
/// The inputs of the CreateJob operation.
/// </summary>
public sealed record CreateJobRequest
{
    /// <summary>
    /// The farm ID of the farm to connect to the job.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The ID of the queue that the job is submitted to.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueuesJobs20231012Request? Body { get; init; }
}
