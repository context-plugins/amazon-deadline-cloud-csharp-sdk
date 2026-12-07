using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Fleets;

/// <summary>
/// The inputs of the UpdateFleet operation.
/// </summary>
public sealed record UpdateFleetRequest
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
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsFleets20231012RequestUpdateFleet? Body { get; init; }
}
