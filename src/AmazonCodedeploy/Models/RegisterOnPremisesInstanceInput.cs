using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record RegisterOnPremisesInstanceInput
{
    /// <summary>
    /// The name of the on-premises instance to register.
    /// </summary>
    [JsonPropertyName("instanceName")]
    public required string InstanceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the IAM session to associate with the on-premises instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamSessionArn")]
    public string? IamSessionArn { get; init; }

    /// <summary>
    /// The ARN of the user to associate with the on-premises instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iamUserArn")]
    public string? IamUserArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
