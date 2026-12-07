using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.QueueLimitAssociations;

/// <summary>
/// The inputs of the CreateQueueLimitAssociation operation.
/// </summary>
public sealed record CreateQueueLimitAssociationRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the queue and limit to associate.
    /// </summary>
    public required string FarmId { get; init; }

    public FarmsQueueLimitAssociations20231012Request? Body { get; init; }
}
