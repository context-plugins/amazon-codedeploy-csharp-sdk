using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record ListDeploymentTargetsInput
{
    /// <summary>
    /// The unique ID of a deployment.
    /// </summary>
    [JsonPropertyName("deploymentId")]
    public required string DeploymentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A token identifier returned from the previous ListDeploymentTargets call. It can be used to return the next set of deployment targets in the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// A key used to filter the returned targets. The two valid values are: TargetStatus - A TargetStatus filter string can be Failed, InProgress, Pending, Ready, Skipped, Succeeded, or Unknown. ServerInstanceLabel - A ServerInstanceLabel filter string can be Blue or Green.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetFilters")]
    public IReadOnlyDictionary<string, JsonElement>? TargetFilters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDeploymentTargetsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeploymentId.ValueEquals(other.DeploymentId)
            && NextToken.ValueEquals(other.NextToken)
            && TargetFilters.ValueEquals(other.TargetFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeploymentId);
        hash.AddValue(NextToken);
        hash.AddValue(TargetFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
