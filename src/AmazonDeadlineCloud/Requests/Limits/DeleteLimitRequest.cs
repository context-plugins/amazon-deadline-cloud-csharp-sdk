namespace AmazonDeadlineCloud.Requests.Limits;

/// <summary>
/// The inputs of the DeleteLimit operation.
/// </summary>
public sealed record DeleteLimitRequest
{
    /// <summary>
    /// The unique identifier of the farm that contains the limit to delete.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique identifier of the limit to delete.
    /// </summary>
    public required string LimitId { get; init; }
}
