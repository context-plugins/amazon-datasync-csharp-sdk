using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Operations;

/// <summary>
/// The inputs of the UpdateLocationS3 operation.
/// </summary>
public sealed record UpdateLocationS3OperationRequest
{
    public required XAmzTargetUpdateLocationS3 XAmzTarget { get; init; }
}
