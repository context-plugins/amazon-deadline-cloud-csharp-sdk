namespace AmazonDeadlineCloud.Requests.Fleets;

/// <summary>
/// The inputs of the DeleteFleet operation.
/// </summary>
public sealed record DeleteFleetRequest
{
    /// <summary>
    /// The farm ID of the farm to remove from the fleet.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the fleet to delete.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }
}
