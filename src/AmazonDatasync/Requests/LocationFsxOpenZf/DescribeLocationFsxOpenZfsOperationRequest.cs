using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxOpenZf;

/// <summary>
/// The inputs of the DescribeLocationFsxOpenZfs operation.
/// </summary>
public sealed record DescribeLocationFsxOpenZfsOperationRequest
{
    public required XAmzTargetDescribeLocationFsxOpenZfs XAmzTarget { get; init; }
}
