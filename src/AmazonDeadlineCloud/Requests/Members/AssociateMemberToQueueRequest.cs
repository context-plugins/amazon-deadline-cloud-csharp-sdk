using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the AssociateMemberToQueue operation.
/// </summary>
public sealed record AssociateMemberToQueueRequest
{
    /// <summary>
    /// The farm ID of the queue to associate with the member.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The ID of the queue to associate to the member.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The member's principal ID to associate with the queue.
    /// </summary>
    public required string PrincipalId { get; init; }

    public FarmsQueuesMembersPrincipalId20231012Request? Body { get; init; }
}
