using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record GetQueueResponse
{
    /// <summary>
    /// The farm ID for the queue.
    /// </summary>
    [JsonPropertyName("farmId")]
    public required string FarmId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The queue ID.
    /// </summary>
    [JsonPropertyName("queueId")]
    public required string QueueId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The status of the queue. ACTIVE–The queue is active. SCHEDULING–The queue is scheduling. SCHEDULING_BLOCKED–The queue scheduling is blocked. See the provided reason.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsDeadlineCloudQueuesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The default action taken on a queue if a budget wasn't configured.
    /// </summary>
    [JsonPropertyName("defaultBudgetAction")]
    public required DefaultBudgetAction DefaultBudgetAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason the queue was blocked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockedReason")]
    public BlockedReason? BlockedReason { get; init; }

    /// <summary>
    /// The date and time the resource was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The user or system that created this resource.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the resource was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The user or system that updated this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The description of the queue. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobAttachmentSettings")]
    public JobAttachmentSettings? JobAttachmentSettings { get; init; }

    /// <summary>
    /// The IAM role ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// A list of the required file system location names in the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredFileSystemLocationNames")]
    public IReadOnlyList<string>? RequiredFileSystemLocationNames { get; init; }

    /// <summary>
    /// The storage profile IDs for the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedStorageProfileIds")]
    public IReadOnlyList<string>? AllowedStorageProfileIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobRunAsUser")]
    public JobRunAsUser? JobRunAsUser { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConfiguration")]
    public SchedulingConfiguration? SchedulingConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetQueueResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FarmId.ValueEquals(other.FarmId)
            && QueueId.ValueEquals(other.QueueId)
            && DisplayName.ValueEquals(other.DisplayName)
            && Status.ValueEquals(other.Status)
            && DefaultBudgetAction.ValueEquals(other.DefaultBudgetAction)
            && BlockedReason.ValueEquals(other.BlockedReason)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && Description.ValueEquals(other.Description)
            && JobAttachmentSettings.ValueEquals(other.JobAttachmentSettings)
            && RoleArn.ValueEquals(other.RoleArn)
            && RequiredFileSystemLocationNames.ValueEquals(other.RequiredFileSystemLocationNames)
            && AllowedStorageProfileIds.ValueEquals(other.AllowedStorageProfileIds)
            && JobRunAsUser.ValueEquals(other.JobRunAsUser)
            && SchedulingConfiguration.ValueEquals(other.SchedulingConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FarmId);
        hash.AddValue(QueueId);
        hash.AddValue(DisplayName);
        hash.AddValue(Status);
        hash.AddValue(DefaultBudgetAction);
        hash.AddValue(BlockedReason);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(Description);
        hash.AddValue(JobAttachmentSettings);
        hash.AddValue(RoleArn);
        hash.AddValue(RequiredFileSystemLocationNames);
        hash.AddValue(AllowedStorageProfileIds);
        hash.AddValue(JobRunAsUser);
        hash.AddValue(SchedulingConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
