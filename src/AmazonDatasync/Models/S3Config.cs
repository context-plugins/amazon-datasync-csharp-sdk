using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record S3Config
{
    /// <summary>
    /// Specifies the ARN of the IAM role that DataSync uses to access your S3 bucket.
    /// </summary>
    [JsonPropertyName("BucketAccessRoleArn")]
    public required string BucketAccessRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
