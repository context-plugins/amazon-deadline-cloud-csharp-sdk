using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.StorageProfiles;

/// <summary>
/// The inputs of the UpdateStorageProfile operation.
/// </summary>
public sealed record UpdateStorageProfileRequest
{
    /// <summary>
    /// The farm ID to update.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The storage profile ID to update.
    /// </summary>
    public required string StorageProfileId { get; init; }

    /// <summary>
    /// The unique token which the server uses to recognize retries of the same request.
    /// </summary>
    public string? XAmzClientToken { get; init; }

    public FarmsStorageProfiles20231012RequestUpdateStorageProfile? Body { get; init; }
}
