using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.AmazonDatasyncRestApi;

/// <summary>
/// The inputs of the DescribeTask operation.
/// </summary>
public sealed record DescribeTaskOperationRequest
{
    public required XAmzTargetDescribeTask XAmzTarget { get; init; }
}
