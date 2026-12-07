using System.Collections.Generic;

namespace AmazonDeadlineCloud.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of the resource to remove the tag from.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// They keys of the tag.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
