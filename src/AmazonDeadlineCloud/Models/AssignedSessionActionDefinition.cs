using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AssignedSessionActionDefinition
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("envEnter")]
    public AssignedEnvironmentEnterSessionActionDefinition? EnvEnter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("envExit")]
    public AssignedEnvironmentExitSessionActionDefinition? EnvExit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskRun")]
    public AssignedTaskRunSessionActionDefinition? TaskRun { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("syncInputJobAttachments")]
    public AssignedSyncInputJobAttachmentsSessionActionDefinition? SyncInputJobAttachments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
