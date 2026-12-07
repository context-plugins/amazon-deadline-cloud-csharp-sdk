namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the AssumeFleetRoleForWorker operation.
/// </summary>
public sealed record AssumeFleetRoleForWorkerRequest
{
    /// <summary>
    /// The farm ID for the fleet's farm.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID that contains the worker.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The ID of the worker assuming the fleet role.
    /// </summary>
    public required string WorkerId { get; init; }
}
