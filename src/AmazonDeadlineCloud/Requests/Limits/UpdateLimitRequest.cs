using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Limits;

/// <summary>
/// The inputs of the UpdateLimit operation.
/// </summary>
public sealed record UpdateLimitRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the limit.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique identifier of the limit to update.
    /// </summary>
    public required string LimitId { get; init; }

    public FarmsLimits20231012RequestUpdateLimit? Body { get; init; }
}
