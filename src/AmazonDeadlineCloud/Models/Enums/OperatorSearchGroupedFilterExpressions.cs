using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The operators to include in the search.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorSearchGroupedFilterExpressions>))]
public sealed class OperatorSearchGroupedFilterExpressions : OpenStringEnum<OperatorSearchGroupedFilterExpressions>
{
    private OperatorSearchGroupedFilterExpressions(string value) : base(value)
    {
    }

    public static readonly OperatorSearchGroupedFilterExpressions And = new("AND");

    public static readonly OperatorSearchGroupedFilterExpressions Or = new("OR");

    public TResult Match<TResult>(Func<TResult> onAnd, Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
