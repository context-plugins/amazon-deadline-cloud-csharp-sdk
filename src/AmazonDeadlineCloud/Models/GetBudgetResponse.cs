using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record GetBudgetResponse
{
    /// <summary>
    /// The budget ID.
    /// </summary>
    [JsonPropertyName("budgetId")]
    public required string BudgetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("usageTrackingResource")]
    public required UsageTrackingResource UsageTrackingResource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the budget. ACTIVE–Get a budget being evaluated. INACTIVE–Get an inactive budget. This can include expired, canceled, or deleted statuses.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusGetBudgetResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The display name of the budget. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The consumed usage limit for the budget.
    /// </summary>
    [JsonPropertyName("approximateDollarLimit")]
    public required double ApproximateDollarLimit { get; init; }

    [JsonPropertyName("usages")]
    public required ConsumedUsages Usages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The date and time the resource was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The user or system that updated this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The date and time the resource was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The description of the budget. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The budget actions for the budget.
    /// </summary>
    [JsonPropertyName("actions")]
    public required IReadOnlyList<ResponseBudgetAction> Actions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("schedule")]
    public required BudgetSchedule Schedule
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the queue stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queueStoppedAt")]
    public DateTimeOffset? QueueStoppedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetBudgetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BudgetId.ValueEquals(other.BudgetId)
            && UsageTrackingResource.ValueEquals(other.UsageTrackingResource)
            && Status.ValueEquals(other.Status)
            && DisplayName.ValueEquals(other.DisplayName)
            && ApproximateDollarLimit.ValueEquals(other.ApproximateDollarLimit)
            && Usages.ValueEquals(other.Usages)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Description.ValueEquals(other.Description)
            && Actions.ValueEquals(other.Actions)
            && Schedule.ValueEquals(other.Schedule)
            && QueueStoppedAt.ValueEquals(other.QueueStoppedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BudgetId);
        hash.AddValue(UsageTrackingResource);
        hash.AddValue(Status);
        hash.AddValue(DisplayName);
        hash.AddValue(ApproximateDollarLimit);
        hash.AddValue(Usages);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedBy);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Description);
        hash.AddValue(Actions);
        hash.AddValue(Schedule);
        hash.AddValue(QueueStoppedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
