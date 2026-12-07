using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationSmb;

/// <summary>
/// The inputs of the DescribeLocationSmb operation.
/// </summary>
public sealed record DescribeLocationSmbOperationRequest
{
    public required XAmzTargetDescribeLocationSmb XAmzTarget { get; init; }
}
