using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The tag propagation mode for the customer managed fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TagPropagationMode>))]
public sealed class TagPropagationMode : OpenStringEnum<TagPropagationMode>
{
    private TagPropagationMode(string value) : base(value)
    {
    }

    public static readonly TagPropagationMode NoPropagation = new("NO_PROPAGATION");

    public static readonly TagPropagationMode PropagateTagsToWorkersAtLaunch = new(
        "PROPAGATE_TAGS_TO_WORKERS_AT_LAUNCH");

    public TResult Match<TResult>(Func<TResult> onNoPropagation,
        Func<TResult> onPropagateTagsToWorkersAtLaunch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoPropagation => onNoPropagation(),
            _ when this == PropagateTagsToWorkersAtLaunch => onPropagateTagsToWorkersAtLaunch(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoPropagation, Action onPropagateTagsToWorkersAtLaunch, Action<string> otherwise)
    {
        if (this == NoPropagation) onNoPropagation();
        else if (this == PropagateTagsToWorkersAtLaunch) onPropagateTagsToWorkersAtLaunch();
        else otherwise(Value);
    }
}
