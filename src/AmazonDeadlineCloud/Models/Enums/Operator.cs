using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The type of comparison to use to filter the results.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed class Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator Equal = new("EQUAL");

    public static readonly Operator NotEqual = new("NOT_EQUAL");

    public static readonly Operator GreaterThanEqualTo = new("GREATER_THAN_EQUAL_TO");

    public static readonly Operator GreaterThan = new("GREATER_THAN");

    public static readonly Operator LessThanEqualTo = new("LESS_THAN_EQUAL_TO");

    public static readonly Operator LessThan = new("LESS_THAN");

    public static readonly Operator AnyEquals = new("ANY_EQUALS");

    public static readonly Operator AllNotEquals = new("ALL_NOT_EQUALS");

    public TResult Match<TResult>(Func<TResult> onEqual,
        Func<TResult> onNotEqual,
        Func<TResult> onGreaterThanEqualTo,
        Func<TResult> onGreaterThan,
        Func<TResult> onLessThanEqualTo,
        Func<TResult> onLessThan,
        Func<TResult> onAnyEquals,
        Func<TResult> onAllNotEquals,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Equal => onEqual(),
            _ when this == NotEqual => onNotEqual(),
            _ when this == GreaterThanEqualTo => onGreaterThanEqualTo(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == LessThanEqualTo => onLessThanEqualTo(),
            _ when this == LessThan => onLessThan(),
            _ when this == AnyEquals => onAnyEquals(),
            _ when this == AllNotEquals => onAllNotEquals(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqual,
        Action onNotEqual,
        Action onGreaterThanEqualTo,
        Action onGreaterThan,
        Action onLessThanEqualTo,
        Action onLessThan,
        Action onAnyEquals,
        Action onAllNotEquals,
        Action<string> otherwise)
    {
        if (this == Equal) onEqual();
        else if (this == NotEqual) onNotEqual();
        else if (this == GreaterThanEqualTo) onGreaterThanEqualTo();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == LessThanEqualTo) onLessThanEqualTo();
        else if (this == LessThan) onLessThan();
        else if (this == AnyEquals) onAnyEquals();
        else if (this == AllNotEquals) onAllNotEquals();
        else otherwise(Value);
    }
}
