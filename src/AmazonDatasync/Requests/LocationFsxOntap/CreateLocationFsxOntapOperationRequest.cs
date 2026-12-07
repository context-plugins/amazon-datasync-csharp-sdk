using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxOntap;

/// <summary>
/// The inputs of the CreateLocationFsxOntap operation.
/// </summary>
public sealed record CreateLocationFsxOntapOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationFsxOntapApi XAmzTarget { get; init; }
}
