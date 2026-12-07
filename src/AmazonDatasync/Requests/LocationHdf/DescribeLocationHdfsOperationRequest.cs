using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationHdf;

/// <summary>
/// The inputs of the DescribeLocationHdfs operation.
/// </summary>
public sealed record DescribeLocationHdfsOperationRequest
{
    public required XAmzTargetDescribeLocationHdfs XAmzTarget { get; init; }
}
