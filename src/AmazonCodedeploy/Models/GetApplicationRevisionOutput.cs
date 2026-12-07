using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record GetApplicationRevisionOutput
{
    /// <summary>
    /// The name of the application that corresponds to the revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationName")]
    public string? ApplicationName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public RevisionLocation? Revision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revisionInfo")]
    public GenericRevisionInfo? RevisionInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
