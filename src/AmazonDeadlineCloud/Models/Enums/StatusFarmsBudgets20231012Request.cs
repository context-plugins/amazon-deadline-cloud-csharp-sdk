using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// Updates the status of the budget. ACTIVE–The budget is being evaluated. INACTIVE–The budget is inactive. This can include Expired, Canceled, or deleted Deleted statuses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusFarmsBudgets20231012Request>))]
public sealed class StatusFarmsBudgets20231012Request : OpenStringEnum<StatusFarmsBudgets20231012Request>
{
    private StatusFarmsBudgets20231012Request(string value) : base(value)
    {
    }

    public static readonly StatusFarmsBudgets20231012Request Active = new("ACTIVE");

    public static readonly StatusFarmsBudgets20231012Request Inactive = new("INACTIVE");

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
