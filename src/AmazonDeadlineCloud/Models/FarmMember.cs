using System;
using System.Text.Json.Serialization;
using AmazonDeadlineCloud.Core.Models;
using AmazonDeadlineCloud.Models.Enums;

namespace AmazonDeadlineCloud.Models;

public record FarmMember
{
    /// <summary>
    /// The farm ID of the farm member.
    /// </summary>
    [JsonPropertyName("farmId")]
    public required string FarmId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The principal ID of the farm member.
    /// </summary>
    [JsonPropertyName("principalId")]
    public required string PrincipalId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The principal type of the farm member.
    /// </summary>
    [JsonPropertyName("principalType")]
    public required PrincipalType PrincipalType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identity store ID of the farm member.
    /// </summary>
    [JsonPropertyName("identityStoreId")]
    public required string IdentityStoreId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The farm member's membership level.
    /// </summary>
    [JsonPropertyName("membershipLevel")]
    public required MembershipLevel MembershipLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
