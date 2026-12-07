using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;
using AmazonCodedeploy.Models.Enums;

namespace AmazonCodedeploy.Models;

public record DeploymentConfigInfo
{
    /// <summary>
    /// The deployment configuration ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfigId")]
    public string? DeploymentConfigId { get; init; }

    /// <summary>
    /// The deployment configuration name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentConfigName")]
    public string? DeploymentConfigName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minimumHealthyHosts")]
    public MinimumHealthyHosts? MinimumHealthyHosts { get; init; }

    /// <summary>
    /// The time at which the deployment configuration was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The destination platform type for the deployment (Lambda, Server, or ECS).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("computePlatform")]
    public ComputePlatformVariantVeytha? ComputePlatform { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trafficRoutingConfig")]
    public TrafficRoutingConfig? TrafficRoutingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("zonalConfig")]
    public ZonalConfig? ZonalConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
