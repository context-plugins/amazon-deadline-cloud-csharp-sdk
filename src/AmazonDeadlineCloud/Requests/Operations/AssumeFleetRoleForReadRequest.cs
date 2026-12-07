namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the AssumeFleetRoleForRead operation.
/// </summary>
public sealed record AssumeFleetRoleForReadRequest
{
    /// <summary>
    /// The farm ID for the fleet's farm.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID.
    /// </summary>
    public required string FleetId { get; init; }
}
