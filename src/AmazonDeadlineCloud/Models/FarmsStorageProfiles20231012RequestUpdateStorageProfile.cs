using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsStorageProfiles20231012RequestUpdateStorageProfile
{
    /// <summary>
    /// The display name of the storage profile to update. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The OS system to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("osFamily")]
    public OsFamilyFarmsStorageProfiles20231012RequestUpdateStorageProfile? OsFamily { get; init; }

    /// <summary>
    /// The file system location names to add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSystemLocationsToAdd")]
    public IReadOnlyList<FileSystemLocation>? FileSystemLocationsToAdd { get; init; }

    /// <summary>
    /// The file system location names to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSystemLocationsToRemove")]
    public IReadOnlyList<FileSystemLocation>? FileSystemLocationsToRemove { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsStorageProfiles20231012RequestUpdateStorageProfile? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && OsFamily.ValueEquals(other.OsFamily)
            && FileSystemLocationsToAdd.ValueEquals(other.FileSystemLocationsToAdd)
            && FileSystemLocationsToRemove.ValueEquals(other.FileSystemLocationsToRemove)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(OsFamily);
        hash.AddValue(FileSystemLocationsToAdd);
        hash.AddValue(FileSystemLocationsToRemove);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
