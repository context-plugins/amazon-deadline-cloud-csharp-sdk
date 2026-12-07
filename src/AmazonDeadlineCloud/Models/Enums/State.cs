using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The state of the volume.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State PendingCreation = new("PENDING_CREATION");

    public static readonly State PendingAttachment = new("PENDING_ATTACHMENT");

    public static readonly State InUse = new("IN_USE");

    public static readonly State Available = new("AVAILABLE");

    public static readonly State PendingDeletion = new("PENDING_DELETION");

    public TResult Match<TResult>(Func<TResult> onPendingCreation,
        Func<TResult> onPendingAttachment,
        Func<TResult> onInUse,
        Func<TResult> onAvailable,
        Func<TResult> onPendingDeletion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingCreation => onPendingCreation(),
            _ when this == PendingAttachment => onPendingAttachment(),
            _ when this == InUse => onInUse(),
            _ when this == Available => onAvailable(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingCreation,
        Action onPendingAttachment,
        Action onInUse,
        Action onAvailable,
        Action onPendingDeletion,
        Action<string> otherwise)
    {
        if (this == PendingCreation) onPendingCreation();
        else if (this == PendingAttachment) onPendingAttachment();
        else if (this == InUse) onInUse();
        else if (this == Available) onAvailable();
        else if (this == PendingDeletion) onPendingDeletion();
        else otherwise(Value);
    }
}
