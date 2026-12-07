using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Requests.LocationFsxWindow;

/// <summary>
/// The inputs of the CreateLocationFsxWindows operation.
/// </summary>
public sealed record CreateLocationFsxWindowsOperationRequest
{
    public required XAmzTargetAwsDataSyncLocationFsxWindowApi XAmzTarget { get; init; }
}
