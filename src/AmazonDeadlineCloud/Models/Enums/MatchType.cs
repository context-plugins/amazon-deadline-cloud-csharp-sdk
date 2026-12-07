using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// Specifies how Deadline Cloud matches your search term in the results. If you don't specify a matchType the default is FUZZY_MATCH. FUZZY_MATCH - Matches if a portion of the search term is found in the result. CONTAINS - Matches if the exact search term is contained in the result.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatchType>))]
public sealed class MatchType : OpenStringEnum<MatchType>
{
    private MatchType(string value) : base(value)
    {
    }

    public static readonly MatchType FuzzyMatch = new("FUZZY_MATCH");

    public static readonly MatchType Contains = new("CONTAINS");

    public TResult Match<TResult>(Func<TResult> onFuzzyMatch,
        Func<TResult> onContains,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FuzzyMatch => onFuzzyMatch(),
            _ when this == Contains => onContains(),
            _ => otherwise(Value)
        };

    public void Match(Action onFuzzyMatch, Action onContains, Action<string> otherwise)
    {
        if (this == FuzzyMatch) onFuzzyMatch();
        else if (this == Contains) onContains();
        else otherwise(Value);
    }
}
