using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationEf;

/// <summary>
/// The inputs of the DescribeLocationEfs operation.
/// </summary>
public sealed record DescribeLocationEfsOperationRequest
{
    public required XAmzTargetDescribeLocationEfs XAmzTarget { get; init; }
}
