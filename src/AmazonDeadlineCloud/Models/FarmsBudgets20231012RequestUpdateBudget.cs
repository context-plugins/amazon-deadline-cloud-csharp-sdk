using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsBudgets20231012RequestUpdateBudget
{
    /// <summary>
    /// The display name of the budget to update. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// The description of the budget to update. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Updates the status of the budget. ACTIVE–The budget is being evaluated. INACTIVE–The budget is inactive. This can include Expired, Canceled, or deleted Deleted statuses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusFarmsBudgets20231012Request? Status { get; init; }

    /// <summary>
    /// The dollar limit to update on the budget. Based on consumed usage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approximateDollarLimit")]
    public double? ApproximateDollarLimit { get; init; }

    /// <summary>
    /// The budget actions to add. Budget actions specify what happens when the budget runs out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsToAdd")]
    public IReadOnlyList<BudgetActionToAdd>? ActionsToAdd { get; init; }

    /// <summary>
    /// The budget actions to remove from the budget.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsToRemove")]
    public IReadOnlyList<BudgetActionToRemove>? ActionsToRemove { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public BudgetSchedule? Schedule { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsBudgets20231012RequestUpdateBudget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && ApproximateDollarLimit.ValueEquals(other.ApproximateDollarLimit)
            && ActionsToAdd.ValueEquals(other.ActionsToAdd)
            && ActionsToRemove.ValueEquals(other.ActionsToRemove)
            && Schedule.ValueEquals(other.Schedule)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(ApproximateDollarLimit);
        hash.AddValue(ActionsToAdd);
        hash.AddValue(ActionsToRemove);
        hash.AddValue(Schedule);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
