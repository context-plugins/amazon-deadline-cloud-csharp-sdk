using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The status of the budget. ACTIVE–Get a budget being evaluated. INACTIVE–Get an inactive budget. This can include expired, canceled, or deleted statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetBudgetResponse>))]
public sealed class StatusGetBudgetResponse : OpenStringEnum<StatusGetBudgetResponse>
{
    private StatusGetBudgetResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetBudgetResponse Active = new("ACTIVE");

    public static readonly StatusGetBudgetResponse Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
