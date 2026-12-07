namespace AmazonDeadlineCloud.Requests.Members;

/// <summary>
/// The inputs of the ListFarmMembers operation.
/// </summary>
public sealed record ListFarmMembersRequest
{
    /// <summary>
    /// The farm ID.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
