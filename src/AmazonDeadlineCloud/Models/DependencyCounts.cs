using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record DependencyCounts
{
    /// <summary>
    /// The number of resolved dependencies.
    /// </summary>
    [JsonPropertyName("dependenciesResolved")]
    public required int DependenciesResolved { get; init; }

    /// <summary>
    /// The number of unresolved dependencies.
    /// </summary>
    [JsonPropertyName("dependenciesUnresolved")]
    public required int DependenciesUnresolved { get; init; }

    /// <summary>
    /// The number of consumers resolved.
    /// </summary>
    [JsonPropertyName("consumersResolved")]
    public required int ConsumersResolved { get; init; }

    /// <summary>
    /// The number of unresolved consumers.
    /// </summary>
    [JsonPropertyName("consumersUnresolved")]
    public required int ConsumersUnresolved { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
