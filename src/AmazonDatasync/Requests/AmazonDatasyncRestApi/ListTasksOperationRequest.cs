using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.AmazonDatasyncRestApi;

/// <summary>
/// The inputs of the ListTasks operation.
/// </summary>
public sealed record ListTasksOperationRequest
{
    public required XAmzTargetListTasks XAmzTarget { get; init; }
}
