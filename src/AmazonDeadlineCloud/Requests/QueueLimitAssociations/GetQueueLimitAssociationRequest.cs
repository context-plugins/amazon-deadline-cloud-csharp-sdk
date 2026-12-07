namespace AmazonDeadlineCloud.Requests.QueueLimitAssociations;

/// <summary>
/// The inputs of the GetQueueLimitAssociation operation.
/// </summary>
public sealed record GetQueueLimitAssociationRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the associated queue and limit.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique identifier of the queue associated with the limit.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The unique identifier of the limit associated with the queue.
    /// </summary>
    public required string LimitId { get; init; }
}
