namespace AmazonDeadlineCloud.Requests.Farms;

/// <summary>
/// The inputs of the ListFarms operation.
/// </summary>
public sealed record ListFarmsRequest
{
    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The principal ID of the member to list on the farm.
    /// </summary>
    public string? PrincipalId { get; init; }
}
