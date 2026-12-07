using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The member's principal type to associate with the job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrincipalTypeFarmsQueuesJobsJobIdMembersPrincipalId20231012Request>))]
public sealed class PrincipalTypeFarmsQueuesJobsJobIdMembersPrincipalId20231012Request : OpenStringEnum<PrincipalTypeFarmsQueuesJobsJobIdMembersPrincipalId20231012Request>
{
    private PrincipalTypeFarmsQueuesJobsJobIdMembersPrincipalId20231012Request(string value) : base(value)
    {
    }

    public static readonly PrincipalTypeFarmsQueuesJobsJobIdMembersPrincipalId20231012Request User = new("USER");

    public static readonly PrincipalTypeFarmsQueuesJobsJobIdMembersPrincipalId20231012Request Group = new("GROUP");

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
