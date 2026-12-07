using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record GitHubLocation
{
    /// <summary>
    /// The GitHub account and repository pair that stores a reference to the commit that represents the bundled artifacts for the application revision. Specified as account/repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repository")]
    public string? Repository { get; init; }

    /// <summary>
    /// The SHA1 commit ID of the GitHub commit that represents the bundled artifacts for the application revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitId")]
    public string? CommitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
