using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record RelatedDeployments
{
    /// <summary>
    /// The deployment ID of the root deployment that triggered this deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoUpdateOutdatedInstancesRootDeploymentId")]
    public string? AutoUpdateOutdatedInstancesRootDeploymentId { get; init; }

    /// <summary>
    /// The deployment IDs of 'auto-update outdated instances' deployments triggered by this deployment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoUpdateOutdatedInstancesDeploymentIds")]
    public IReadOnlyList<string>? AutoUpdateOutdatedInstancesDeploymentIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RelatedDeployments? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AutoUpdateOutdatedInstancesRootDeploymentId.ValueEquals(
                other.AutoUpdateOutdatedInstancesRootDeploymentId)
            && AutoUpdateOutdatedInstancesDeploymentIds.ValueEquals(other.AutoUpdateOutdatedInstancesDeploymentIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AutoUpdateOutdatedInstancesRootDeploymentId);
        hash.AddValue(AutoUpdateOutdatedInstancesDeploymentIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
