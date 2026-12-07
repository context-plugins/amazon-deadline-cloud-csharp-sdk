namespace AmazonDeadlineCloud.Requests.Queues;

/// <summary>
/// The inputs of the GetQueue operation.
/// </summary>
public sealed record GetQueueRequest
{
    /// <summary>
    /// The farm ID of the farm in the queue.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the queue to retrieve.
    /// </summary>
    public required string QueueId { get; init; }
}
