using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueues20231012RequestUpdateQueue
{
    /// <summary>
    /// The display name of the queue to update. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The description of the queue to update. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The default action to take for a queue update if a budget isn't configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultBudgetAction")]
    public DefaultBudgetActionFarmsQueues20231012RequestUpdateQueue? DefaultBudgetAction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobAttachmentSettings")]
    public JobAttachmentSettings? JobAttachmentSettings { get; init; }

    /// <summary>
    /// The IAM role ARN that's used to run jobs from this queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobRunAsUser")]
    public JobRunAsUser? JobRunAsUser { get; init; }

    /// <summary>
    /// The required file system location names to add to the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredFileSystemLocationNamesToAdd")]
    public IReadOnlyList<string>? RequiredFileSystemLocationNamesToAdd { get; init; }

    /// <summary>
    /// The required file system location names to remove from the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredFileSystemLocationNamesToRemove")]
    public IReadOnlyList<string>? RequiredFileSystemLocationNamesToRemove { get; init; }

    /// <summary>
    /// The storage profile IDs to add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedStorageProfileIdsToAdd")]
    public IReadOnlyList<string>? AllowedStorageProfileIdsToAdd { get; init; }

    /// <summary>
    /// The storage profile ID to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedStorageProfileIdsToRemove")]
    public IReadOnlyList<string>? AllowedStorageProfileIdsToRemove { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConfiguration")]
    public SchedulingConfiguration? SchedulingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsQueues20231012RequestUpdateQueue? other)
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
            && RequiredFileSystemLocationNamesToAdd.ValueEquals(other.RequiredFileSystemLocationNamesToAdd)
            && RequiredFileSystemLocationNamesToRemove.ValueEquals(other.RequiredFileSystemLocationNamesToRemove)
            && AllowedStorageProfileIdsToAdd.ValueEquals(other.AllowedStorageProfileIdsToAdd)
            && AllowedStorageProfileIdsToRemove.ValueEquals(other.AllowedStorageProfileIdsToRemove)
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
        hash.AddValue(RequiredFileSystemLocationNamesToAdd);
        hash.AddValue(RequiredFileSystemLocationNamesToRemove);
        hash.AddValue(AllowedStorageProfileIdsToAdd);
        hash.AddValue(AllowedStorageProfileIdsToRemove);
        hash.AddValue(SchedulingConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
