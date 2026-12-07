namespace AmazonDeadlineCloud.Requests.Farms;

/// <summary>
/// The inputs of the GetFarm operation.
/// </summary>
public sealed record GetFarmRequest
{
    /// <summary>
    /// The farm ID of the farm.
    /// </summary>
    public required string FarmId { get; init; }
}
