using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Farms;

/// <summary>
/// The inputs of the CreateFarm operation.
/// </summary>
public sealed record CreateFarmRequest
{
    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public Farms20231012Request? Body { get; init; }
}
