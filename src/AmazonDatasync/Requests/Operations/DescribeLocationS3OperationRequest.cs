using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Operations;

/// <summary>
/// The inputs of the DescribeLocationS3 operation.
/// </summary>
public sealed record DescribeLocationS3OperationRequest
{
    public required XAmzTargetAwsDataSyncOperationsApi XAmzTarget { get; init; }
}
