using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The member's principal type to associate with the queue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalTypeFarmsQueuesMembersPrincipalId20231012Request>))]
public sealed class PrincipalTypeFarmsQueuesMembersPrincipalId20231012Request : OpenStringEnum<PrincipalTypeFarmsQueuesMembersPrincipalId20231012Request>
{
    private PrincipalTypeFarmsQueuesMembersPrincipalId20231012Request(string value) : base(value)
    {
    }

    public static readonly PrincipalTypeFarmsQueuesMembersPrincipalId20231012Request User = new("USER");

    public static readonly PrincipalTypeFarmsQueuesMembersPrincipalId20231012Request Group = new("GROUP");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Group => onGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onGroup, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Group) onGroup();
        else otherwise(Value);
    }
}
