using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Tasks;

/// <summary>
/// The inputs of the UpdateTask operation.
/// </summary>
public sealed record UpdateTaskRequest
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
    /// The task ID to update.
    /// </summary>
    public required string TaskId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueuesJobsJobIdStepsStepIdTasksTaskId20231012Request? Body { get; init; }
}
