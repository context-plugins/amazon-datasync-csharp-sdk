using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationObjectStorage;

/// <summary>
/// The inputs of the UpdateLocationObjectStorage operation.
/// </summary>
public sealed record UpdateLocationObjectStorageOperationRequest
{
    public required XAmzTargetUpdateLocationObjectStorage XAmzTarget { get; init; }
}
