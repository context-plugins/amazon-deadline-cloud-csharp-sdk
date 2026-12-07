using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The job member's membership level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MembershipLevelJobMember>))]
public sealed class MembershipLevelJobMember : OpenStringEnum<MembershipLevelJobMember>
{
    private MembershipLevelJobMember(string value) : base(value)
    {
    }

    public static readonly MembershipLevelJobMember Viewer = new("VIEWER");

    public static readonly MembershipLevelJobMember Contributor = new("CONTRIBUTOR");

    public static readonly MembershipLevelJobMember Owner = new("OWNER");

    public static readonly MembershipLevelJobMember Manager = new("MANAGER");

    public TResult Match<TResult>(Func<TResult> onViewer,
        Func<TResult> onContributor,
        Func<TResult> onOwner,
        Func<TResult> onManager,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Viewer => onViewer(),
            _ when this == Contributor => onContributor(),
            _ when this == Owner => onOwner(),
            _ when this == Manager => onManager(),
            _ => otherwise(Value)
        };

    public void Match(Action onViewer, Action onContributor, Action onOwner, Action onManager, Action<string> otherwise)
    {
        if (this == Viewer) onViewer();
        else if (this == Contributor) onContributor();
        else if (this == Owner) onOwner();
        else if (this == Manager) onManager();
        else otherwise(Value);
    }
}
