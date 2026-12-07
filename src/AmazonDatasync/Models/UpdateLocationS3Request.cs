using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record UpdateLocationS3Request
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the Amazon S3 transfer location that you're updating.
    /// </summary>
    [JsonPropertyName("LocationArn")]
    public required string LocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies a prefix in the S3 bucket that DataSync reads from or writes to (depending on whether the bucket is a source or destination location). DataSync can't transfer objects with a prefix that begins with a slash (/) or includes //, /./, or /../ patterns. For example: /photos photos//2006/January photos/./2006/February photos/../2006/March
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdirectory")]
    public string? Subdirectory { get; init; }

    /// <summary>
    /// Specifies the storage class that you want your objects to use when Amazon S3 is a transfer destination. For buckets in Amazon Web Services Regions, the storage class defaults to STANDARD. For buckets on Outposts, the storage class defaults to OUTPOSTS. For more information, see Storage class considerations with Amazon S3 transfers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3StorageClass")]
    public S3StorageClassUpdateLocationS3Request? S3StorageClass { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Config")]
    public S3Config? S3Config { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
