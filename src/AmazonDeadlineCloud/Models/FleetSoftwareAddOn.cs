using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;

namespace AmazonDeadlineCloud.Models;

public record FleetSoftwareAddOn
{
    /// <summary>
    /// The name of the software add-on. The supported value is docker.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; } = "docker";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
