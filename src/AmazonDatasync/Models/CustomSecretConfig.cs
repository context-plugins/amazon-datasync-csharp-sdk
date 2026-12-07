using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record CustomSecretConfig
{
    /// <summary>
    /// Specifies the ARN for an Secrets Manager secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretArn")]
    public string? SecretArn { get; init; }

    /// <summary>
    /// Specifies the ARN for the Identity and Access Management role that DataSync uses to access the secret specified for SecretArn.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretAccessRoleArn")]
    public string? SecretAccessRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
