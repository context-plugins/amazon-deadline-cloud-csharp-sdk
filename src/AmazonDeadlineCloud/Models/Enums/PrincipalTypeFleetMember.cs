using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The principal type of the fleet member.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalTypeFleetMember>))]
public sealed class PrincipalTypeFleetMember : OpenStringEnum<PrincipalTypeFleetMember>
{
    private PrincipalTypeFleetMember(string value) : base(value)
    {
    }

    public static readonly PrincipalTypeFleetMember User = new("USER");

    public static readonly PrincipalTypeFleetMember Group = new("GROUP");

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
