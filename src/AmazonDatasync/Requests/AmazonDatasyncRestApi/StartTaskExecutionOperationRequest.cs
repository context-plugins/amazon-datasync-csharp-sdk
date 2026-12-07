using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.AmazonDatasyncRestApi;

/// <summary>
/// The inputs of the StartTaskExecution operation.
/// </summary>
public sealed record StartTaskExecutionOperationRequest
{
    public required XAmzTargetAwsDataSyncAmazonDatasyncRestApiApi XAmzTarget { get; init; }
}
