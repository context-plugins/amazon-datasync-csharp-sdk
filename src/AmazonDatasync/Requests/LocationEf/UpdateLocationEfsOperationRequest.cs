using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationEf;

/// <summary>
/// The inputs of the UpdateLocationEfs operation.
/// </summary>
public sealed record UpdateLocationEfsOperationRequest
{
    public required XAmzTargetUpdateLocationEfs XAmzTarget { get; init; }
}
