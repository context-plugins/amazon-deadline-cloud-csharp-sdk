using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueues20231012Request
{
    /// <summary>
    /// The display name of the queue. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the queue. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The default action to take on a queue if a budget isn't configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultBudgetAction")]
    public DefaultBudgetActionFarmsQueues20231012Request? DefaultBudgetAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobAttachmentSettings")]
    public JobAttachmentSettings? JobAttachmentSettings { get; init; }

    /// <summary>
    /// The IAM role ARN that workers will use while running jobs for this queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobRunAsUser")]
    public JobRunAsUser? JobRunAsUser { get; init; }

    /// <summary>
    /// The file system location name to include in the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredFileSystemLocationNames")]
    public IReadOnlyList<string>? RequiredFileSystemLocationNames { get; init; }

    /// <summary>
    /// The storage profile IDs to include in the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedStorageProfileIds")]
    public IReadOnlyList<string>? AllowedStorageProfileIds { get; init; }

    /// <summary>
    /// Each tag consists of a tag key and a tag value. Tag keys and values are both required, but tag values can be empty strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConfiguration")]
    public SchedulingConfiguration? SchedulingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsQueues20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && DefaultBudgetAction.ValueEquals(other.DefaultBudgetAction)
            && JobAttachmentSettings.ValueEquals(other.JobAttachmentSettings)
            && RoleArn.ValueEquals(other.RoleArn)
            && JobRunAsUser.ValueEquals(other.JobRunAsUser)
            && RequiredFileSystemLocationNames.ValueEquals(other.RequiredFileSystemLocationNames)
            && AllowedStorageProfileIds.ValueEquals(other.AllowedStorageProfileIds)
            && Tags.ValueEquals(other.Tags)
            && SchedulingConfiguration.ValueEquals(other.SchedulingConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(DefaultBudgetAction);
        hash.AddValue(JobAttachmentSettings);
        hash.AddValue(RoleArn);
        hash.AddValue(JobRunAsUser);
        hash.AddValue(RequiredFileSystemLocationNames);
        hash.AddValue(AllowedStorageProfileIds);
        hash.AddValue(Tags);
        hash.AddValue(SchedulingConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
