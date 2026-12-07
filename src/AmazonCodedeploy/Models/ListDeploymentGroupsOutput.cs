using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record ListDeploymentGroupsOutput
{
    /// <summary>
    /// The application name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationName")]
    public string? ApplicationName { get; init; }

    /// <summary>
    /// A list of deployment group names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentGroups")]
    public IReadOnlyList<string>? DeploymentGroups { get; init; }

    /// <summary>
    /// If a large amount of information is returned, an identifier is also returned. It can be used in a subsequent list deployment groups call to return the next set of deployment groups in the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDeploymentGroupsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && DeploymentGroups.ValueEquals(other.DeploymentGroups)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(DeploymentGroups);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
