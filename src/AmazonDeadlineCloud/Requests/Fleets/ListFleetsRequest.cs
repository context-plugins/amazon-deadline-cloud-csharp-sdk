using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Requests.Fleets;

/// <summary>
/// The inputs of the ListFleets operation.
/// </summary>
public sealed record ListFleetsRequest
{
    /// <summary>
    /// The farm ID of the fleets.
    /// </summary>
    public required string FarmId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The principal ID of the members to include in the fleet.
    /// </summary>
    public string? PrincipalId { get; init; }

    /// <summary>
    /// The display names of a list of fleets. This field can store any content. Escape or encode this content before displaying it on a webpage or any other system that might interpret the content of this field.
    /// </summary>
    public string? DisplayName { get; init; }

    /// <summary>
    /// The status of the fleet.
    /// </summary>
    public StatusListFleets? Status { get; init; }
}
