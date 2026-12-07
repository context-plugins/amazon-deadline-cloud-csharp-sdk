using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListBudgets>))]
public sealed class StatusListBudgets : OpenStringEnum<StatusListBudgets>
{
    private StatusListBudgets(string value) : base(value)
    {
    }

    public static readonly StatusListBudgets Active = new("ACTIVE");

    public static readonly StatusListBudgets Inactive = new("INACTIVE");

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
