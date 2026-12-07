namespace AmazonDeadlineCloud.Requests.Queues;

/// <summary>
/// The inputs of the DeleteQueue operation.
/// </summary>
public sealed record DeleteQueueRequest
{
    /// <summary>
    /// The ID of the farm from which to remove the queue.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID of the queue to delete.
    /// </summary>
    public required string QueueId { get; init; }
}
