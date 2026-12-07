using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxOntap;

/// <summary>
/// The inputs of the UpdateLocationFsxOntap operation.
/// </summary>
public sealed record UpdateLocationFsxOntapOperationRequest
{
    public required XAmzTargetUpdateLocationFsxOntap XAmzTarget { get; init; }
}
