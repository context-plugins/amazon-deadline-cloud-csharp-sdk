namespace AmazonDeadlineCloud.Requests.MeteredProducts;

/// <summary>
/// The inputs of the ListAvailableMeteredProducts operation.
/// </summary>
public sealed record ListAvailableMeteredProductsRequest
{
    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
