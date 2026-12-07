using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record GetOnPremisesInstanceInput
{
    /// <summary>
    /// The name of the on-premises instance about which to get information.
    /// </summary>
    [JsonPropertyName("instanceName")]
    public required string InstanceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
