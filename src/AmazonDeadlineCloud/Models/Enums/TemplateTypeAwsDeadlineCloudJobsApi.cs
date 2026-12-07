using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The file type for the job template.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateTypeAwsDeadlineCloudJobsApi>))]
public sealed class TemplateTypeAwsDeadlineCloudJobsApi : OpenStringEnum<TemplateTypeAwsDeadlineCloudJobsApi>
{
    private TemplateTypeAwsDeadlineCloudJobsApi(string value) : base(value)
    {
    }

    public static readonly TemplateTypeAwsDeadlineCloudJobsApi Json = new("JSON");

    public static readonly TemplateTypeAwsDeadlineCloudJobsApi Yaml = new("YAML");

    public TResult Match<TResult>(Func<TResult> onJson, Func<TResult> onYaml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Json => onJson(),
            _ when this == Yaml => onYaml(),
            _ => otherwise(Value)
        };

    public void Match(Action onJson, Action onYaml, Action<string> otherwise)
    {
        if (this == Json) onJson();
        else if (this == Yaml) onYaml();
        else otherwise(Value);
    }
}
