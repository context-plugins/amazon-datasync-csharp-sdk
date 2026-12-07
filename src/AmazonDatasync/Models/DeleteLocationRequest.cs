using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record DeleteLocationRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the location to delete.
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
