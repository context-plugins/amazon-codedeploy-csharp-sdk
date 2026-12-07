using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record GenericRevisionInfo
{
    /// <summary>
    /// A comment about the revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The deployment groups for which this is the current target revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deploymentGroups")]
    public IReadOnlyList<string>? DeploymentGroups { get; init; }

    /// <summary>
    /// When the revision was first used by CodeDeploy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstUsedTime")]
    public DateTimeOffset? FirstUsedTime { get; init; }

    /// <summary>
    /// When the revision was last used by CodeDeploy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUsedTime")]
    public DateTimeOffset? LastUsedTime { get; init; }

    /// <summary>
    /// When the revision was registered with CodeDeploy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registerTime")]
    public DateTimeOffset? RegisterTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GenericRevisionInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && DeploymentGroups.ValueEquals(other.DeploymentGroups)
            && FirstUsedTime.ValueEquals(other.FirstUsedTime)
            && LastUsedTime.ValueEquals(other.LastUsedTime)
            && RegisterTime.ValueEquals(other.RegisterTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(DeploymentGroups);
        hash.AddValue(FirstUsedTime);
        hash.AddValue(LastUsedTime);
        hash.AddValue(RegisterTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
