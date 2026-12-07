namespace AmazonDeadlineCloud.Requests.Volumes;

/// <summary>
/// The inputs of the GetVolume operation.
/// </summary>
public sealed record GetVolumeRequest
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
    /// The volume ID of the volume to retrieve.
    /// </summary>
    public required string VolumeId { get; init; }
}
