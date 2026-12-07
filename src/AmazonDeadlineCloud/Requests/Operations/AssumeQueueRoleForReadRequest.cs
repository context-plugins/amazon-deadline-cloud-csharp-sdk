namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the AssumeQueueRoleForRead operation.
/// </summary>
public sealed record AssumeQueueRoleForReadRequest
{
    /// <summary>
    /// The farm ID of the farm containing the queue.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID.
    /// </summary>
    public required string QueueId { get; init; }
}
