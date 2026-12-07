using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record Attachments
{
    /// <summary>
    /// The manifest properties for the attachments.
    /// </summary>
    [JsonPropertyName("manifests")]
    public required IReadOnlyList<ManifestProperties> Manifests
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file system location for the attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSystem")]
    public FileSystem? FileSystem { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Attachments? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Manifests.ValueEquals(other.Manifests)
            && FileSystem.ValueEquals(other.FileSystem)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Manifests);
        hash.AddValue(FileSystem);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
