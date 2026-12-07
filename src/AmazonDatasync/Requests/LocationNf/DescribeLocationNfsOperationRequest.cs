using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationNf;

/// <summary>
/// The inputs of the DescribeLocationNfs operation.
/// </summary>
public sealed record DescribeLocationNfsOperationRequest
{
    public required XAmzTargetDescribeLocationNfs XAmzTarget { get; init; }
}
