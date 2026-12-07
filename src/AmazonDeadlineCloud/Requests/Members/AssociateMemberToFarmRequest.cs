using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the AssociateMemberToFarm operation.
/// </summary>
public sealed record AssociateMemberToFarmRequest
{
    /// <summary>
    /// The ID of the farm to associate with the member.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The member's principal ID to associate with the farm.
    /// </summary>
    public required string PrincipalId { get; init; }

    public FarmsMembers20231012Request? Body { get; init; }
}
