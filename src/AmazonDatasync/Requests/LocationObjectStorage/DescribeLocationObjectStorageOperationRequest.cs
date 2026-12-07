using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationObjectStorage;

/// <summary>
/// The inputs of the DescribeLocationObjectStorage operation.
/// </summary>
public sealed record DescribeLocationObjectStorageOperationRequest
{
    public required XAmzTargetDescribeLocationObjectStorage XAmzTarget { get; init; }
}
