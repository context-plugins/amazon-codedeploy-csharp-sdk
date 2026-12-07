using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record BlueGreenDeploymentConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terminateBlueInstancesOnDeploymentSuccess")]
    public BlueInstanceTerminationOption? TerminateBlueInstancesOnDeploymentSuccess { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentReadyOption")]
    public DeploymentReadyOption? DeploymentReadyOption { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("greenFleetProvisioningOption")]
    public GreenFleetProvisioningOption? GreenFleetProvisioningOption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
