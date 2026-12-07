using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Requests.Queues;

/// <summary>
/// The inputs of the ListQueues operation.
/// </summary>
public sealed record ListQueuesRequest
{
    /// <summary>
    /// The farm ID of the queue.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The principal IDs to include in the list of queues.
    /// </summary>
    public string? PrincipalId { get; init; }

    /// <summary>
    /// The status of the queues listed. ACTIVE–The queues are active. SCHEDULING–The queues are scheduling. SCHEDULING_BLOCKED–The queue scheduling is blocked for these queues.
    /// </summary>
    public StatusListQueues? Status { get; init; }
}
