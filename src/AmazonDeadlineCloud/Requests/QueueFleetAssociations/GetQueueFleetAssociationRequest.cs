namespace AmazonDeadlineCloud.Requests.QueueFleetAssociations;

/// <summary>
/// The inputs of the GetQueueFleetAssociation operation.
/// </summary>
public sealed record GetQueueFleetAssociationRequest
{
    /// <summary>
    /// The farm ID of the farm that contains the queue-fleet association.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID for the queue-fleet association.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The fleet ID for the queue-fleet association.
    /// </summary>
    public required string FleetId { get; init; }
}
