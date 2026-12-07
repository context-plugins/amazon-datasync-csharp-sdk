using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record GoogleOidcConfig
{
    /// <summary>
    /// Human-readable project name (e.g. "my-project").
    /// </summary>
    [JsonPropertyName("ProjectName")]
    public required string ProjectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Numeric project ID as a string (e.g. "123456789").
    /// </summary>
    [JsonPropertyName("ProjectNumber")]
    public required string ProjectNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable pool name (e.g. "my-pool").
    /// </summary>
    [JsonPropertyName("IdentityPoolName")]
    public required string IdentityPoolName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable provider name (e.g. "my-oidc-provider").
    /// </summary>
    [JsonPropertyName("IdentityProviderName")]
    public required string IdentityProviderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
