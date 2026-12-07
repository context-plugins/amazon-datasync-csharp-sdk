using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DescribeLocationFsxWindowsRequest
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the FSx for Windows File Server location.
    /// </summary>
    [JsonPropertyName("LocationArn")]
    public required string LocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
