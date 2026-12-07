using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Extensions;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record BatchGetApplicationRevisionsOutput
{
    /// <summary>
    /// The name of the application that corresponds to the revisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationName")]
    public string? ApplicationName { get; init; }

    /// <summary>
    /// Information about errors that might have occurred during the API call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Additional information about the revisions, including the type and location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revisions")]
    public IReadOnlyList<RevisionInfo>? Revisions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetApplicationRevisionsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationName.ValueEquals(other.ApplicationName)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && Revisions.ValueEquals(other.Revisions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationName);
        hash.AddValue(ErrorMessage);
        hash.AddValue(Revisions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
