using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record DeleteDeploymentConfigInput
{
    /// <summary>
    /// The name of a deployment configuration associated with the user or Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("deploymentConfigName")]
    public required string DeploymentConfigName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
