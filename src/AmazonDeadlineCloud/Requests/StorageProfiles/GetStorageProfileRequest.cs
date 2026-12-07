namespace AmazonDeadlineCloud.Requests.StorageProfiles;

/// <summary>
/// The inputs of the GetStorageProfile operation.
/// </summary>
public sealed record GetStorageProfileRequest
{
    /// <summary>
    /// The farm ID for the storage profile.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The storage profile ID.
    /// </summary>
    public required string StorageProfileId { get; init; }
}
