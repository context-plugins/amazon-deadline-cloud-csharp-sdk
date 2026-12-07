using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Queues;

/// <summary>
/// The inputs of the CreateQueue operation.
/// </summary>
public sealed record CreateQueueRequest
{
    /// <summary>
    /// The farm ID of the farm to connect to the queue.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsQueues20231012Request? Body { get; init; }
}
