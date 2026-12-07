namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the DisassociateMemberFromQueue operation.
/// </summary>
public sealed record DisassociateMemberFromQueueRequest
{
    /// <summary>
    /// The farm ID for the queue to disassociate from a member.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID of the queue in which you're disassociating from a member.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// A member's principal ID to disassociate from a queue.
    /// </summary>
    public required string PrincipalId { get; init; }
}
