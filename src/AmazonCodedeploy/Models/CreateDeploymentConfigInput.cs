using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record CreateDeploymentConfigInput
{
    /// <summary>
    /// The name of the deployment configuration to create.
    /// </summary>
    [JsonPropertyName("deploymentConfigName")]
    public required string DeploymentConfigName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimumHealthyHosts")]
    public MinimumHealthyHosts? MinimumHealthyHosts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trafficRoutingConfig")]
    public TrafficRoutingConfig? TrafficRoutingConfig { get; init; }

    /// <summary>
    /// The destination platform type for the deployment (Lambda, Server, or ECS).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computePlatform")]
    public ComputePlatformVariantVeytha? ComputePlatform { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("zonalConfig")]
    public ZonalConfig? ZonalConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
