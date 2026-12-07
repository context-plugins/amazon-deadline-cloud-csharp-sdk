using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmsMembers20231012Request
{
    /// <summary>
    /// The principal type of the member to associate with the farm.
    /// </summary>
    [JsonPropertyName("principalType")]
    public required PrincipalTypeFarmsMembers20231012Request PrincipalType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identity store ID of the member to associate with the farm.
    /// </summary>
    [JsonPropertyName("identityStoreId")]
    public required string IdentityStoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The principal's membership level for the associated farm.
    /// </summary>
    [JsonPropertyName("membershipLevel")]
    public required MembershipLevelFarmsMembers20231012Request MembershipLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Region of the IAM Identity Center instance. If not provided, the service defaults to the Region of the farm.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterRegion")]
    public string? IdentityCenterRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
