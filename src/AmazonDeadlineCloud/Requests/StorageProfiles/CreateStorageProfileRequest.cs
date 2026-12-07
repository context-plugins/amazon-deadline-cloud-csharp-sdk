using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.StorageProfiles;

/// <summary>
/// The inputs of the CreateStorageProfile operation.
/// </summary>
public sealed record CreateStorageProfileRequest
{
    /// <summary>
    /// The farm ID of the farm to connect to the storage profile.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsStorageProfiles20231012Request? Body { get; init; }
}
