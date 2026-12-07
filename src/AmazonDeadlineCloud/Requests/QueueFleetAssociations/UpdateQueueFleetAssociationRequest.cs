using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.QueueFleetAssociations;

/// <summary>
/// The inputs of the UpdateQueueFleetAssociation operation.
/// </summary>
public sealed record UpdateQueueFleetAssociationRequest
{
    /// <summary>
    /// The farm ID to update.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID to update.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The fleet ID to update.
    /// </summary>
    public required string FleetId { get; init; }

    public FarmsQueueFleetAssociationsFleetId20231012Request? Body { get; init; }
}
