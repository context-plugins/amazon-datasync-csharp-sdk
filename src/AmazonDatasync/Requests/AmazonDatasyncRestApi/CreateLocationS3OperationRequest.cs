using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.AmazonDatasyncRestApi;

/// <summary>
/// The inputs of the CreateLocationS3 operation.
/// </summary>
public sealed record CreateLocationS3OperationRequest
{
    public required XAmzTargetCreateLocationS3 XAmzTarget { get; init; }
}
