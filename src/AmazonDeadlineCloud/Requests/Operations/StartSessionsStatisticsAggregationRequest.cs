using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the StartSessionsStatisticsAggregation operation.
/// </summary>
public sealed record StartSessionsStatisticsAggregationRequest
{
    /// <summary>
    /// The identifier of the farm that contains queues or fleets to return statistics for.
    /// </summary>
    public required string FarmId { get; init; }

    public FarmsSessionsStatisticsAggregation20231012Request? Body { get; init; }
}
