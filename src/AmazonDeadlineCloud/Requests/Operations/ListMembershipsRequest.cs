using System.Collections.Generic;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Requests.Operations;

/// <summary>
/// The inputs of the ListMemberships operation.
/// </summary>
public sealed record ListMembershipsRequest
{
    /// <summary>
    /// The ID of the IAM Identity Center principal whose Deadline Cloud resource memberships you want to list.
    /// </summary>
    public required string PrincipalId { get; init; }

    /// <summary>
    /// The token for the next set of results, or null to start from the beginning.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return. Use this parameter with NextToken to get results as a set of sequential pages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The identity store ID that contains the principal. This parameter is required for callers that do not use a monitor session.
    /// </summary>
    public string? IdentityStoreId { get; init; }

    /// <summary>
    /// The Region of the IAM Identity Center instance. If not provided, the service defaults to the Amazon Web Services Region in which you make the request.
    /// </summary>
    public string? IdentityCenterRegion { get; init; }

    /// <summary>
    /// The resource types to include when listing the principal's memberships. If not specified, memberships for all supported resource types are returned.
    /// </summary>
    public IReadOnlyList<ResourceType>? ResourceTypes { get; init; }
}
