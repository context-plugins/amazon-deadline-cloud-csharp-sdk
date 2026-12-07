namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the DisassociateMemberFromFarm operation.
/// </summary>
public sealed record DisassociateMemberFromFarmRequest
{
    /// <summary>
    /// The farm ID of the farm to disassociate from the member.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// A member's principal ID to disassociate from a farm.
    /// </summary>
    public required string PrincipalId { get; init; }
}
