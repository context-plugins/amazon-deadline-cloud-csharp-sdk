using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.QueueLimitAssociations;

/// <summary>
/// The inputs of the UpdateQueueLimitAssociation operation.
/// </summary>
public sealed record UpdateQueueLimitAssociationRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the associated queues and limits.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique identifier of the queue associated to the limit.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The unique identifier of the limit associated to the queue.
    /// </summary>
    public required string LimitId { get; init; }

    public FarmsQueueLimitAssociationsLimitId20231012Request? Body { get; init; }
}
