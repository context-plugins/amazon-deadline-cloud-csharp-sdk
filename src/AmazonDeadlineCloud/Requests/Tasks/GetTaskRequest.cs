namespace AmazonDeadlineCloud.Requests.Tasks;

/// <summary>
/// The inputs of the GetTask operation.
/// </summary>
public sealed record GetTaskRequest
{
    /// <summary>
    /// The farm ID of the farm connected to the task.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the queue connected to the task.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID of the job connected to the task.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The step ID for the step connected to the task.
    /// </summary>
    public required string StepId { get; init; }

    /// <summary>
    /// The task ID.
    /// </summary>
    public required string TaskId { get; init; }
}
