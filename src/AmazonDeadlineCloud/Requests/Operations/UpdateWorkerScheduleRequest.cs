using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the UpdateWorkerSchedule operation.
/// </summary>
public sealed record UpdateWorkerScheduleRequest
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

    public FarmsFleetsWorkersWorkerIdSchedule20231012Request? Body { get; init; }
}
