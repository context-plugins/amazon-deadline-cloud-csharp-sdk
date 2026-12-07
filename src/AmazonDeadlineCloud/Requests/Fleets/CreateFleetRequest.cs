using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Fleets;

/// <summary>
/// The inputs of the CreateFleet operation.
/// </summary>
public sealed record CreateFleetRequest
{
    /// <summary>
    /// The farm ID of the farm to connect to the fleet.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsFleets20231012Request? Body { get; init; }
}
