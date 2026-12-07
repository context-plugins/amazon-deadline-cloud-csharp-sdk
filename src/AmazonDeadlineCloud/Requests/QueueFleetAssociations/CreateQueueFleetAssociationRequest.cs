using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.QueueFleetAssociations;

/// <summary>
/// The inputs of the CreateQueueFleetAssociation operation.
/// </summary>
public sealed record CreateQueueFleetAssociationRequest
{
    /// <summary>
    /// The ID of the farm that the queue and fleet belong to.
    /// </summary>
    public required string FarmId { get; init; }

    public FarmsQueueFleetAssociations20231012Request? Body { get; init; }
}
