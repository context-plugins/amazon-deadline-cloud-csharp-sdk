using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Steps;

/// <summary>
/// The inputs of the UpdateStep operation.
/// </summary>
public sealed record UpdateStepRequest
{
    /// <summary>
    /// The farm ID to update.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID to update.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID to update.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The step ID to update.
    /// </summary>
    public required string StepId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueuesJobsJobIdStepsStepId20231012Request? Body { get; init; }
}
