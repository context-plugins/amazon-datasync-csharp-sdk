using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Operations;

/// <summary>
/// The inputs of the DeleteLocation operation.
/// </summary>
public sealed record DeleteLocationOperationRequest
{
    public required XAmzTargetDeleteLocation XAmzTarget { get; init; }
}
