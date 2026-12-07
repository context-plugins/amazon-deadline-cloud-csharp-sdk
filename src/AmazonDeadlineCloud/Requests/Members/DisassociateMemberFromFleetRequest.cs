namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the DisassociateMemberFromFleet operation.
/// </summary>
public sealed record DisassociateMemberFromFleetRequest
{
    /// <summary>
    /// The farm ID of the fleet to disassociate a member from.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the fleet to from which to disassociate a member.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// A member's principal ID to disassociate from a fleet.
    /// </summary>
    public required string PrincipalId { get; init; }
}
