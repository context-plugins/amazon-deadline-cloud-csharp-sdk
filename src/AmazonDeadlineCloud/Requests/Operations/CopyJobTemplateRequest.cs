using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the CopyJobTemplate operation.
/// </summary>
public sealed record CopyJobTemplateRequest
{
    /// <summary>
    /// The farm ID to copy.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID to copy.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID to copy.
    /// </summary>
    public required string JobId { get; init; }

    public FarmsQueuesJobsJobIdTemplate20231012Request? Body { get; init; }
}
