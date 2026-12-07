namespace AmazonDeadlineCloud.Requests.MeteredProducts;

/// <summary>
/// The inputs of the DeleteMeteredProduct operation.
/// </summary>
public sealed record DeleteMeteredProductRequest
{
    /// <summary>
    /// The ID of the license endpoint from which to remove the metered product.
    /// </summary>
    public required string LicenseEndpointId { get; init; }

    /// <summary>
    /// The product ID to remove from the license endpoint.
    /// </summary>
    public required string ProductId { get; init; }
}
