using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record BatchGetDeploymentsInput
{
    /// <summary>
    /// A list of deployment IDs, separated by spaces. The maximum number of deployment IDs you can specify is 25.
    /// </summary>
    [JsonPropertyName("deploymentIds")]
    public required IReadOnlyList<string> DeploymentIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetDeploymentsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeploymentIds.ValueEquals(other.DeploymentIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeploymentIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
