using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The template type to update.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateTypeFarmsQueuesEnvironmentsQueueEnvironmentId20231012Request>))]
public sealed class TemplateTypeFarmsQueuesEnvironmentsQueueEnvironmentId20231012Request : OpenStringEnum<TemplateTypeFarmsQueuesEnvironmentsQueueEnvironmentId20231012Request>
{
    private TemplateTypeFarmsQueuesEnvironmentsQueueEnvironmentId20231012Request(string value) : base(value)
    {
    }

    public static readonly TemplateTypeFarmsQueuesEnvironmentsQueueEnvironmentId20231012Request Json = new("JSON");

    public static readonly TemplateTypeFarmsQueuesEnvironmentsQueueEnvironmentId20231012Request Yaml = new("YAML");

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
