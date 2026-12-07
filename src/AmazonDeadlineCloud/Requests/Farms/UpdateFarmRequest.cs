using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Farms;

/// <summary>
/// The inputs of the UpdateFarm operation.
/// </summary>
public sealed record UpdateFarmRequest
{
    /// <summary>
    /// The farm ID to update.
    /// </summary>
    public required string FarmId { get; init; }

    public Farms20231012RequestUpdateFarm? Body { get; init; }
}
