using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record CopyJobTemplateResponse
{
    /// <summary>
    /// The format of the job template, either JSON or YAML.
    /// </summary>
    [JsonPropertyName("templateType")]
    public required TemplateTypeAwsDeadlineCloudOperationsApi TemplateType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
