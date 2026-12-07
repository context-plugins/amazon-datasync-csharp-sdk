using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxLustre;

/// <summary>
/// The inputs of the DescribeLocationFsxLustre operation.
/// </summary>
public sealed record DescribeLocationFsxLustreOperationRequest
{
    public required XAmzTargetDescribeLocationFsxLustre XAmzTarget { get; init; }
}
