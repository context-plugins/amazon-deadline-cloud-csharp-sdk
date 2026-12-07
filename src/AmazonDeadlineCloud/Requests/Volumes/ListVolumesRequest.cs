namespace AmazonDeadlineCloud.Requests.Volumes;

/// <summary>
/// The inputs of the ListVolumes operation.
/// </summary>
public sealed record ListVolumesRequest
{
    /// <summary>
    /// The farm ID of the farm that contains the fleet.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the fleet that contains the volumes.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
