namespace AmazonDeadlineCloud.Requests.Workers;

/// <summary>
/// The inputs of the DeleteWorker operation.
/// </summary>
public sealed record DeleteWorkerRequest
{
    /// <summary>
    /// The farm ID of the worker to delete.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the worker to delete.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The worker ID of the worker to delete.
    /// </summary>
    public required string WorkerId { get; init; }
}
