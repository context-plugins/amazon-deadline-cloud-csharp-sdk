using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Limits;

/// <summary>
/// The inputs of the CreateLimit operation.
/// </summary>
public sealed record CreateLimitRequest
{
    /// <summary>
    /// The farm ID of the farm that contains the limit.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsLimits20231012Request? Body { get; init; }
}
