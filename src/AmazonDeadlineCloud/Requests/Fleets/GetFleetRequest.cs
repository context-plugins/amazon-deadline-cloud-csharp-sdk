namespace AmazonDeadlineCloud.Requests.Fleets;

/// <summary>
/// The inputs of the GetFleet operation.
/// </summary>
public sealed record GetFleetRequest
{
    /// <summary>
    /// The farm ID of the farm in the fleet.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the fleet to get.
    /// </summary>
    public required string FleetId { get; init; }
}
