using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.Operations;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceOperationRequest
{
    public required XAmzTargetListTagsForResource XAmzTarget { get; init; }
}
