using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The format of the job template, either JSON or YAML.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateTypeAwsDeadlineCloudOperationsApi>))]
public sealed class TemplateTypeAwsDeadlineCloudOperationsApi : OpenStringEnum<TemplateTypeAwsDeadlineCloudOperationsApi>
{
    private TemplateTypeAwsDeadlineCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly TemplateTypeAwsDeadlineCloudOperationsApi Json = new("JSON");

    public static readonly TemplateTypeAwsDeadlineCloudOperationsApi Yaml = new("YAML");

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
