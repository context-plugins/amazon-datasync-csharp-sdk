using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Operations;

/// <summary>
/// The inputs of the ListLocations operation.
/// </summary>
public sealed record ListLocationsOperationRequest
{
    public required XAmzTargetListLocations XAmzTarget { get; init; }
}
