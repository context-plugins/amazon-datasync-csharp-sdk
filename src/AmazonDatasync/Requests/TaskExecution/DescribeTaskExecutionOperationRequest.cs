using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.TaskExecution;

/// <summary>
/// The inputs of the DescribeTaskExecution operation.
/// </summary>
public sealed record DescribeTaskExecutionOperationRequest
{
    public required XAmzTargetDescribeTaskExecution XAmzTarget { get; init; }
}
