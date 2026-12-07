using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationEf;

/// <summary>
/// The inputs of the CreateLocationEfs operation.
/// </summary>
public sealed record CreateLocationEfsOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationEfApi XAmzTarget { get; init; }
}
