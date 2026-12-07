using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record JobEntityIdentifiersUnion
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDetails")]
    public JobDetailsIdentifiers? JobDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobAttachmentDetails")]
    public JobAttachmentDetailsIdentifiers? JobAttachmentDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stepDetails")]
    public StepDetailsIdentifiers? StepDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentDetails")]
    public EnvironmentDetailsIdentifiers? EnvironmentDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
