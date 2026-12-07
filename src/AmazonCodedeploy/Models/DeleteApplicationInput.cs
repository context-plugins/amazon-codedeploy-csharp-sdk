using System;
using System.Text.Json.Serialization;
using AmazonCodedeploy.Core.Models;

namespace AmazonCodedeploy.Models;

public record DeleteApplicationInput
{
    /// <summary>
    /// The name of an CodeDeploy application associated with the user or Amazon Web Services account.
    /// </summary>
    [JsonPropertyName("applicationName")]
    public required string ApplicationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
