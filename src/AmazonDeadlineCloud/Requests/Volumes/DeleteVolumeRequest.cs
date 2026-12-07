namespace AmazonDeadlineCloud.Requests.Volumes;

/// <summary>
/// The inputs of the DeleteVolume operation.
/// </summary>
public sealed record DeleteVolumeRequest
{
    /// <summary>
    /// The farm ID of the farm that contains the fleet.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The fleet ID of the fleet that contains the volume.
    /// </summary>
    public required string FleetId { get; init; }

    /// <summary>
    /// The volume ID of the volume to delete.
    /// </summary>
    public required string VolumeId { get; init; }
}
