using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record GetStorageProfileForQueueResponse
{
    /// <summary>
    /// The storage profile ID.
    /// </summary>
    [JsonPropertyName("storageProfileId")]
    public required string StorageProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name of the storage profile connected to a queue. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operating system of the storage profile in the queue.
    /// </summary>
    [JsonPropertyName("osFamily")]
    public required OsFamilyAwsDeadlineCloudStorageProfilesApi OsFamily
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The location of the files for the storage profile within the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSystemLocations")]
    public IReadOnlyList<FileSystemLocation>? FileSystemLocations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetStorageProfileForQueueResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StorageProfileId.ValueEquals(other.StorageProfileId)
            && DisplayName.ValueEquals(other.DisplayName)
            && OsFamily.ValueEquals(other.OsFamily)
            && FileSystemLocations.ValueEquals(other.FileSystemLocations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StorageProfileId);
        hash.AddValue(DisplayName);
        hash.AddValue(OsFamily);
        hash.AddValue(FileSystemLocations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
