using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Workers;

/// <summary>
/// The inputs of the UpdateWorker operation.
/// </summary>
public sealed record UpdateWorkerRequest
{
    /// <summary>
    /// The farm ID to update.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID to update.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The worker ID to update.
    /// </summary>
    public required string WorkerId { get; init; }

    public FarmsFleetsWorkersWorkerId20231012Request? Body { get; init; }
}
