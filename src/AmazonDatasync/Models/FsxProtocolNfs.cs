using System.Text.Json.Serialization;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record FsxProtocolNfs
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MountOptions")]
    public NfsMountOptions? MountOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
