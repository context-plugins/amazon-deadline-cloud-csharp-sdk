using AmazonDeadlineCloud.Models;

namespace AmazonDeadlineCloud.Requests.Tags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The ARN of the resource to apply tags to.
    /// </summary>
    public required string ResourceArn { get; init; }

    public ListTagsForResourceResponse? Body { get; init; }
}
