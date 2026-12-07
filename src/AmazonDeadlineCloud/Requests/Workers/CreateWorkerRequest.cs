using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Workers;

/// <summary>
/// The inputs of the CreateWorker operation.
/// </summary>
public sealed record CreateWorkerRequest
{
    /// <summary>
    /// The farm ID of the farm to connect to the worker.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID to connect to the worker.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsFleetsWorkers20231012Request? Body { get; init; }
}
