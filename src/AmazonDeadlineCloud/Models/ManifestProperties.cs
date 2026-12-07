using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record ManifestProperties
{
    /// <summary>
    /// The file system location name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSystemLocationName")]
    public string? FileSystemLocationName { get; init; }

    /// <summary>
    /// The file's root path.
    /// </summary>
    [JsonPropertyName("rootPath")]
    public required string RootPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format of the root path.
    /// </summary>
    [JsonPropertyName("rootPathFormat")]
    public required RootPathFormat RootPathFormat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file path relative to the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputRelativeDirectories")]
    public IReadOnlyList<string>? OutputRelativeDirectories { get; init; }

    /// <summary>
    /// The file path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputManifestPath")]
    public string? InputManifestPath { get; init; }

    /// <summary>
    /// The hash value of the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputManifestHash")]
    public string? InputManifestHash { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManifestProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FileSystemLocationName.ValueEquals(other.FileSystemLocationName)
            && RootPath.ValueEquals(other.RootPath)
            && RootPathFormat.ValueEquals(other.RootPathFormat)
            && OutputRelativeDirectories.ValueEquals(other.OutputRelativeDirectories)
            && InputManifestPath.ValueEquals(other.InputManifestPath)
            && InputManifestHash.ValueEquals(other.InputManifestHash)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FileSystemLocationName);
        hash.AddValue(RootPath);
        hash.AddValue(RootPathFormat);
        hash.AddValue(OutputRelativeDirectories);
        hash.AddValue(InputManifestPath);
        hash.AddValue(InputManifestHash);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
