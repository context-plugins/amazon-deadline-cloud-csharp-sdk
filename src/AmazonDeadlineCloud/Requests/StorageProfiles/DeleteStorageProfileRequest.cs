namespace AmazonDeadlineCloud.Requests.StorageProfiles;

/// <summary>
/// The inputs of the DeleteStorageProfile operation.
/// </summary>
public sealed record DeleteStorageProfileRequest
{
    /// <summary>
    /// The farm ID of the farm from which to remove the storage profile.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The storage profile ID of the storage profile to delete.
    /// </summary>
    public required string StorageProfileId { get; init; }
}
