using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationNf;

/// <summary>
/// The inputs of the UpdateLocationNfs operation.
/// </summary>
public sealed record UpdateLocationNfsOperationRequest
{
    public required XAmzTargetUpdateLocationNfs XAmzTarget { get; init; }
}
