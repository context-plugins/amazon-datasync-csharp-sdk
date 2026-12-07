using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationObjectStorage;

/// <summary>
/// The inputs of the CreateLocationObjectStorage operation.
/// </summary>
public sealed record CreateLocationObjectStorageOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationObjectStorageApi XAmzTarget { get; init; }
}
