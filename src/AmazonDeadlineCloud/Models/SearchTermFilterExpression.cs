using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record SearchTermFilterExpression
{
    /// <summary>
    /// The term to search for.
    /// </summary>
    [JsonPropertyName("searchTerm")]
    public required string SearchTerm
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies how Deadline Cloud matches your search term in the results. If you don't specify a matchType the default is FUZZY_MATCH. FUZZY_MATCH - Matches if a portion of the search term is found in the result. CONTAINS - Matches if the exact search term is contained in the result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchType")]
    public MatchType? MatchType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
