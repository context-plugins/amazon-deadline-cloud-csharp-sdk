namespace AmazonDeadlineCloud.Requests.Farms;

/// <summary>
/// The inputs of the DeleteFarm operation.
/// </summary>
public sealed record DeleteFarmRequest
{
    /// <summary>
    /// The farm ID of the farm to delete.
    /// </summary>
    public required string FarmId { get; init; }
}
