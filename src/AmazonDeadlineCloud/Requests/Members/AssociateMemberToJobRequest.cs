using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the AssociateMemberToJob operation.
/// </summary>
public sealed record AssociateMemberToJobRequest
{
    /// <summary>
    /// The farm ID of the job to associate with the member.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The queue ID to associate to the member.
    /// </summary>
    public required string QueueId { get; init; }

    /// <summary>
    /// The job ID to associate with the member.
    /// </summary>
    public required string JobId { get; init; }

    /// <summary>
    /// The member's principal ID to associate with the job.
    /// </summary>
    public required string PrincipalId { get; init; }

    public FarmsQueuesJobsJobIdMembersPrincipalId20231012Request? Body { get; init; }
}
