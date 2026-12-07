namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the DisassociateMemberFromJob operation.
/// </summary>
public sealed record DisassociateMemberFromJobRequest
{
    /// <summary>
    /// The farm ID for the job to disassociate from the member.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID connected to a job for which you're disassociating a member.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID to disassociate from a member in a job.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// A member's principal ID to disassociate from a job.
    /// </summary>
    public required string PrincipalId { get; init; }
}
