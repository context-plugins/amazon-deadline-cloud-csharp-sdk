namespace AmazonDeadlineCloud.Requests.QueueFleetAssociations;

/// <summary>
/// The inputs of the DeleteQueueFleetAssociation operation.
/// </summary>
public sealed record DeleteQueueFleetAssociationRequest
{
    /// <summary>
    /// The farm ID of the farm that holds the queue-fleet association.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID of the queue-fleet association.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The fleet ID of the queue-fleet association.
    /// </summary>
    public required string FleetId { get; init; }
}
