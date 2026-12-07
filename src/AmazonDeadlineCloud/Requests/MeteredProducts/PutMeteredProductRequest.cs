namespace AmazonDeadlineCloud.Requests.MeteredProducts;

/// <summary>
/// The inputs of the PutMeteredProduct operation.
/// </summary>
public sealed record PutMeteredProductRequest
{
    /// <summary>
    /// The license endpoint ID to add to the metered product.
    /// </summary>
    public required string LicenseEndpointId { get; init; }

    /// <summary>
    /// The product ID to add to the metered product.
    /// </summary>
    public required string ProductId { get; init; }
}
