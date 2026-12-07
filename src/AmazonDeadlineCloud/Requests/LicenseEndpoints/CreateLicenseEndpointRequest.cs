using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.LicenseEndpoints;

/// <summary>
/// The inputs of the CreateLicenseEndpoint operation.
/// </summary>
public sealed record CreateLicenseEndpointRequest
{
    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public LicenseEndpoints20231012Request? Body { get; init; }
}
