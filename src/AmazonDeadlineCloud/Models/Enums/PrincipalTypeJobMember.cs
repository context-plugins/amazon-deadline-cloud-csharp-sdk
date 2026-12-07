using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The principal type of the job member.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalTypeJobMember>))]
public sealed class PrincipalTypeJobMember : OpenStringEnum<PrincipalTypeJobMember>
{
    private PrincipalTypeJobMember(string value) : base(value)
    {
    }

    public static readonly PrincipalTypeJobMember User = new("USER");

    public static readonly PrincipalTypeJobMember Group = new("GROUP");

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
