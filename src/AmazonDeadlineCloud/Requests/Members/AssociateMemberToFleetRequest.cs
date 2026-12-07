using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the AssociateMemberToFleet operation.
/// </summary>
public sealed record AssociateMemberToFleetRequest
{
    /// <summary>
    /// The farm ID of the fleet to associate with the member.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The ID of the fleet to associate with a member.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The member's principal ID to associate with a fleet.
    /// </summary>
    public required string PrincipalId { get; init; }

    public FarmsFleetsMembersPrincipalId20231012Request? Body { get; init; }
}
