using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The type of template for the queue environment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateType>))]
public sealed class TemplateType : OpenStringEnum<TemplateType>
{
    private TemplateType(string value) : base(value)
    {
    }

    public static readonly TemplateType Json = new("JSON");

    public static readonly TemplateType Yaml = new("YAML");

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
