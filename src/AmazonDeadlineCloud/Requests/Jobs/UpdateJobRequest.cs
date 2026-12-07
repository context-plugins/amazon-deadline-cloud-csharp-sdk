using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Jobs;

/// <summary>
/// The inputs of the UpdateJob operation.
/// </summary>
public sealed record UpdateJobRequest
{
    /// <summary>
    /// The farm ID of the job to update.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID of the job to update.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID to update.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueuesJobsJobId20231012Request? Body { get; init; }
}
