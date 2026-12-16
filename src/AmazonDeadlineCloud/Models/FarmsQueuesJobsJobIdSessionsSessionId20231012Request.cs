using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record FarmsQueuesJobsJobIdSessionsSessionId20231012Request
{
    /// <summary>
    /// The life cycle status to update in the session.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("targetLifecycleStatus")]
    public string TargetLifecycleStatus { get; private init; } = "ENDED";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
