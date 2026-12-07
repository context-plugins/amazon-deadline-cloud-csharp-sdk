using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetJobEntity operation.
/// </summary>
public sealed record BatchGetJobEntityRequest
{
    /// <summary>
    /// The farm ID of the worker that's fetching job details. The worker must have an assignment on a job to fetch job details.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the worker that's fetching job details. The worker must have an assignment on a job to fetch job details.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The worker ID of the worker containing the job details to get.
    /// </summary>
    public required string WorkerId { get; init; }

    public FarmsFleetsWorkersWorkerIdBatchGetJobEntity20231012Request? Body { get; init; }
}
