namespace AmazonDeadlineCloud.Requests.Limits;

/// <summary>
/// The inputs of the GetLimit operation.
/// </summary>
public sealed record GetLimitRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the limit.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique identifier of the limit to return.
    /// </summary>
    public required string LimitId { get; init; }
}
