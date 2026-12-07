using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationAzureBlob;

/// <summary>
/// The inputs of the UpdateLocationAzureBlob operation.
/// </summary>
public sealed record UpdateLocationAzureBlobOperationRequest
{
    public required XAmzTargetUpdateLocationAzureBlob XAmzTarget { get; init; }
}
