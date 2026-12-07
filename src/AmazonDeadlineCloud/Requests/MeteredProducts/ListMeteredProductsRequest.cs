namespace AmazonDeadlineCloud.Requests.MeteredProducts;

/// <summary>
/// The inputs of the ListMeteredProducts operation.
/// </summary>
public sealed record ListMeteredProductsRequest
{
    /// <summary>
    /// The license endpoint ID to include on the list of metered products.
    /// </summary>
    public required string LicenseEndpointId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }
}
