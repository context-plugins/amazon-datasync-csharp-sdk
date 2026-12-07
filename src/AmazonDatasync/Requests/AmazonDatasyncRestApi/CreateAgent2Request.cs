using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.AmazonDatasyncRestApi;

/// <summary>
/// The inputs of the CreateAgent2 operation.
/// </summary>
public sealed record CreateAgent2Request
{
    public required XAmzTargetCreateAgent XAmzTarget { get; init; }
}
