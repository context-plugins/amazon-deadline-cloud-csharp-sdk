using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Extensions;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record FarmsBudgets20231012Request
{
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
    /// The description of the budget. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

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
    /// The dollar limit based on consumed usage.
    /// </summary>
    [JsonPropertyName("approximateDollarLimit")]
    public required double ApproximateDollarLimit { get; init; }

    /// <summary>
    /// The budget actions to specify what happens when the budget runs out.
    /// </summary>
    [JsonPropertyName("actions")]
    public required IReadOnlyList<BudgetActionToAdd> Actions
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
    /// Each tag consists of a tag key and a tag value. Tag keys and values are both required, but tag values can be empty strings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FarmsBudgets20231012Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && UsageTrackingResource.ValueEquals(other.UsageTrackingResource)
            && ApproximateDollarLimit.ValueEquals(other.ApproximateDollarLimit)
            && Actions.ValueEquals(other.Actions)
            && Schedule.ValueEquals(other.Schedule)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(UsageTrackingResource);
        hash.AddValue(ApproximateDollarLimit);
        hash.AddValue(Actions);
        hash.AddValue(Schedule);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
