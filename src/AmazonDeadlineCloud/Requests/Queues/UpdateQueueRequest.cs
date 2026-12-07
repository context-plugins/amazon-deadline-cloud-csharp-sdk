using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Queues;

/// <summary>
/// The inputs of the UpdateQueue operation.
/// </summary>
public sealed record UpdateQueueRequest
{
    /// <summary>
    /// The farm ID to update in the queue.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID to update.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The idempotency token to update in the queue.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueues20231012RequestUpdateQueue? Body { get; init; }
}
