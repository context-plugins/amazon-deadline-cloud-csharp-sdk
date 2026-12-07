namespace AmazonDeadlineCloud.Requests.LicenseEndpoints;

/// <summary>
/// The inputs of the GetLicenseEndpoint operation.
/// </summary>
public sealed record GetLicenseEndpointRequest
{
    /// <summary>
    /// The license endpoint ID.
    /// </summary>
    public required string LicenseEndpointId { get; init; }
}
