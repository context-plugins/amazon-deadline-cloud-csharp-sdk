using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Enum;

namespace AmazonDeadlineCloud.Models.Enums;

/// <summary>
/// The principal's membership level for the associated job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request>))]
public sealed class MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request : OpenStringEnum<MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request>
{
    private MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request(string value) : base(value)
    {
    }

    public static readonly MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request Viewer = new("VIEWER");

    public static readonly MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request Contributor = new(
        "CONTRIBUTOR");

    public static readonly MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request Owner = new("OWNER");

    public static readonly MembershipLevelFarmsQueuesJobsJobIdMembersPrincipalId20231012Request Manager = new(
        "MANAGER");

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
