namespace AmazonDeadlineCloud.Requests.Environments;

/// <summary>
/// The inputs of the DeleteQueueEnvironment operation.
/// </summary>
public sealed record DeleteQueueEnvironmentRequest
{
    /// <summary>
    /// The farm ID of the farm from which to remove the queue environment.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID of the queue environment to delete.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The queue environment ID of the queue environment to delete.
    /// </summary>
    public required string QueueEnvironmentId { get; init; }
}
