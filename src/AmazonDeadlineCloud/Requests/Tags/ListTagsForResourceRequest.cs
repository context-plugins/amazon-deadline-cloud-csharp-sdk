namespace AmazonDeadlineCloud.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The resource ARN to list tags for.
    /// </summary>
    public required string ResourceArn { get; init; }
}
