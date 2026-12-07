namespace AmazonDeadlineCloud.Requests.QueueLimitAssociations;

/// <summary>
/// The inputs of the DeleteQueueLimitAssociation operation.
/// </summary>
public sealed record DeleteQueueLimitAssociationRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the queue and limit to disassociate.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique identifier of the queue to disassociate.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The unique identifier of the limit to disassociate.
    /// </summary>
    public required string LimitId { get; init; }
}
