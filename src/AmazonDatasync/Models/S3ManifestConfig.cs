using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record S3ManifestConfig
{
    /// <summary>
    /// Specifies the Amazon S3 object key of your manifest. This can include a prefix (for example, prefix/my-manifest.csv).
    /// </summary>
    [JsonPropertyName("ManifestObjectPath")]
    public required string ManifestObjectPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the Identity and Access Management (IAM) role that allows DataSync to access your manifest. For more information, see Providing DataSync access to your manifest.
    /// </summary>
    [JsonPropertyName("BucketAccessRoleArn")]
    public required string BucketAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the S3 bucket where you're hosting your manifest.
    /// </summary>
    [JsonPropertyName("S3BucketArn")]
    public required string S3BucketArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the object version ID of the manifest that you want DataSync to use. If you don't set this, DataSync uses the latest version of the object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestObjectVersionId")]
    public string? ManifestObjectVersionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
