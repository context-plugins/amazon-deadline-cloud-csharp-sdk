namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the AssumeQueueRoleForWorker operation.
/// </summary>
public sealed record AssumeQueueRoleForWorkerRequest
{
    /// <summary>
    /// The farm ID of the worker assuming the queue role.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the worker assuming the queue role.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The worker ID of the worker assuming the queue role.
    /// </summary>
    public required string WorkerId { get; init; }

    /// <summary>
    /// The queue ID of the worker assuming the queue role.
    /// </summary>
    public required string QueueId { get; init; }
}
