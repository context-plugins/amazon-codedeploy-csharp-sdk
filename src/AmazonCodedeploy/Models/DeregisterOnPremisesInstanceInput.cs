using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record DeregisterOnPremisesInstanceInput
{
    /// <summary>
    /// The name of the on-premises instance to deregister.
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
