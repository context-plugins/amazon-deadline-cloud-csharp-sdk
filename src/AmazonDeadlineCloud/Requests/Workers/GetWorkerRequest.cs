namespace AmazonDeadlineCloud.Requests.Workers;

/// <summary>
/// The inputs of the GetWorker operation.
/// </summary>
public sealed record GetWorkerRequest
{
    /// <summary>
    /// The farm ID for the worker.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the worker.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The worker ID.
    /// </summary>
    public required string WorkerId { get; init; }
}
