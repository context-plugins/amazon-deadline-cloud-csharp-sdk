namespace AmazonDeadlineCloud.Requests.LicenseEndpoints;

/// <summary>
/// The inputs of the DeleteLicenseEndpoint operation.
/// </summary>
public sealed record DeleteLicenseEndpointRequest
{
    /// <summary>
    /// The license endpoint ID of the license endpoint to delete.
    /// </summary>
    public required string LicenseEndpointId { get; init; }
}
