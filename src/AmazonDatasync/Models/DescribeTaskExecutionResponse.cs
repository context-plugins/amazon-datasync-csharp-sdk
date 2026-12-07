using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record DescribeTaskExecutionResponse
{
    /// <summary>
    /// The ARN of the task execution that you wanted information about. TaskExecutionArn is hierarchical and includes TaskArn for the task that was executed. For example, a TaskExecution value with the ARN arn:aws:datasync:us-east-1:111222333444:task/task-0208075f79cedf4a2/execution/exec-08ef1e88ec491019b executed the task with the ARN arn:aws:datasync:us-east-1:111222333444:task/task-0208075f79cedf4a2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskExecutionArn")]
    public string? TaskExecutionArn { get; init; }

    /// <summary>
    /// The status of the task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsDataSyncTaskExecutionApi? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public Options? Options { get; init; }

    /// <summary>
    /// A list of filter rules that exclude specific data during your transfer. For more information and examples, see Filtering data transferred by DataSync.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Excludes")]
    public IReadOnlyList<FilterRule>? Excludes { get; init; }

    /// <summary>
    /// A list of filter rules that include specific data during your transfer. For more information and examples, see Filtering data transferred by DataSync.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Includes")]
    public IReadOnlyList<FilterRule>? Includes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestConfig")]
    public ManifestConfig? ManifestConfig { get; init; }

    /// <summary>
    /// The time that DataSync sends the request to start the task execution. For non-queued tasks, LaunchTime and StartTime are typically the same. For queued tasks, LaunchTime is typically later than StartTime because previously queued tasks must finish running before newer tasks can begin.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The number of files, objects, and directories that DataSync expects to transfer over the network. This value is calculated while DataSync prepares the transfer. How this gets calculated depends primarily on your task’s transfer mode configuration: If TranserMode is set to CHANGED - The calculation is based on comparing the content of the source and destination locations and determining the difference that needs to be transferred. The difference can include: Anything that's added or modified at the source location. Anything that's in both locations and modified at the destination after an initi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedFilesToTransfer")]
    public int? EstimatedFilesToTransfer { get; init; }

    /// <summary>
    /// The number of logical bytes that DataSync expects to write to the destination location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedBytesToTransfer")]
    public int? EstimatedBytesToTransfer { get; init; }

    /// <summary>
    /// The number of files, objects, and directories that DataSync actually transfers over the network. This value is updated periodically during your task execution when something is read from the source and sent over the network. If DataSync fails to transfer something, this value can be less than EstimatedFilesToTransfer. In some cases, this value can also be greater than EstimatedFilesToTransfer. This element is implementation-specific for some location types, so don't use it as an exact indication of what's transferring or to monitor your task execution. For Enhanced mode tasks, this counter onl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesTransferred")]
    public int? FilesTransferred { get; init; }

    /// <summary>
    /// The number of logical bytes that DataSync actually writes to the destination location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BytesWritten")]
    public int? BytesWritten { get; init; }

    /// <summary>
    /// The number of bytes that DataSync sends to the network before compression (if compression is possible). For the number of bytes transferred over the network, see BytesCompressed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BytesTransferred")]
    public int? BytesTransferred { get; init; }

    /// <summary>
    /// The number of physical bytes that DataSync transfers over the network after compression (if compression is possible). This number is typically less than BytesTransferred unless the data isn't compressible.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BytesCompressed")]
    public int? BytesCompressed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Result")]
    public TaskExecutionResultDetail? Result { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskReportConfig")]
    public TaskReportConfig? TaskReportConfig { get; init; }

    /// <summary>
    /// The number of files, objects, and directories that DataSync actually deletes in your destination location. If you don't configure your task to delete data in the destination that isn't in the source, the value is always 0. For Enhanced mode tasks, this counter only includes files or objects. Directories are counted in FoldersDeleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesDeleted")]
    public int? FilesDeleted { get; init; }

    /// <summary>
    /// The number of files, objects, and directories that DataSync skips during your transfer. For Enhanced mode tasks, this counter only includes files or objects. Directories are counted in FoldersSkipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesSkipped")]
    public int? FilesSkipped { get; init; }

    /// <summary>
    /// The number of files, objects, and directories that DataSync verifies during your transfer. When you configure your task to verify only the data that's transferred, DataSync doesn't verify directories in some situations or files that fail to transfer. For Enhanced mode tasks, this counter only includes files or objects. Directories are counted in FoldersVerified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesVerified")]
    public int? FilesVerified { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReportResult")]
    public ReportResult? ReportResult { get; init; }

    /// <summary>
    /// The number of files, objects, and directories that DataSync expects to delete in your destination location. If you don't configure your task to delete data in the destination that isn't in the source, the value is always 0. For Enhanced mode tasks, this counter only includes files or objects. Directories are counted in EstimatedFoldersToDelete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedFilesToDelete")]
    public int? EstimatedFilesToDelete { get; init; }

    /// <summary>
    /// The task mode that you're using. For more information, see Choosing a task mode for your data transfer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskMode")]
    public TaskModeVariantXvirzk? TaskMode { get; init; }

    /// <summary>
    /// The number of files or objects that DataSync will attempt to transfer after comparing your source and destination locations. Applies only to Enhanced mode tasks. This counter isn't applicable if you configure your task to transfer all data. In that scenario, DataSync copies everything from the source to the destination without comparing differences between the locations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesPrepared")]
    public int? FilesPrepared { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesListed")]
    public TaskExecutionFilesListedDetail? FilesListed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FilesFailed")]
    public TaskExecutionFilesFailedDetail? FilesFailed { get; init; }

    /// <summary>
    /// The number of directories that DataSync expects to delete in your destination location. If you don't configure your task to delete data in the destination that isn't in the source, the value is always 0. Applies only to Enhanced mode tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedFoldersToDelete")]
    public int? EstimatedFoldersToDelete { get; init; }

    /// <summary>
    /// The number of directories that DataSync expects to transfer over the network. This value is calculated as DataSync prepares directories to transfer. How this gets calculated depends primarily on your task’s transfer mode configuration: If TranserMode is set to CHANGED - The calculation is based on comparing the content of the source and destination locations and determining the difference that needs to be transferred. The difference can include: Anything that's added or modified at the source location. Anything that's in both locations and modified at the destination after an initial transfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedFoldersToTransfer")]
    public int? EstimatedFoldersToTransfer { get; init; }

    /// <summary>
    /// The number of directories that DataSync skips during your transfer. Applies only to Enhanced mode tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoldersSkipped")]
    public int? FoldersSkipped { get; init; }

    /// <summary>
    /// The number of directories that DataSync will attempt to transfer after comparing your source and destination locations. Applies only to Enhanced mode tasks. This counter isn't applicable if you configure your task to transfer all data. In that scenario, DataSync copies everything from the source to the destination without comparing differences between the locations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoldersPrepared")]
    public int? FoldersPrepared { get; init; }

    /// <summary>
    /// The number of directories that DataSync actually transfers over the network. This value is updated periodically during your task execution when something is read from the source and sent over the network. If DataSync fails to transfer something, this value can be less than EstimatedFoldersToTransfer. In some cases, this value can also be greater than EstimatedFoldersToTransfer. Applies only to Enhanced mode tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoldersTransferred")]
    public int? FoldersTransferred { get; init; }

    /// <summary>
    /// The number of directories that DataSync verifies during your transfer. Applies only to Enhanced mode tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoldersVerified")]
    public int? FoldersVerified { get; init; }

    /// <summary>
    /// The number of directories that DataSync actually deletes in your destination location. If you don't configure your task to delete data in the destination that isn't in the source, the value is always 0. Applies only to Enhanced mode tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoldersDeleted")]
    public int? FoldersDeleted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoldersListed")]
    public TaskExecutionFoldersListedDetail? FoldersListed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FoldersFailed")]
    public TaskExecutionFoldersFailedDetail? FoldersFailed { get; init; }

    /// <summary>
    /// The time that the task execution actually begins. For non-queued tasks, LaunchTime and StartTime are typically the same. For queued tasks, LaunchTime is typically later than StartTime because previously queued tasks must finish running before newer tasks can begin.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTime")]
    public DateTimeOffset? LaunchTime { get; init; }

    /// <summary>
    /// The time that the transfer task ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeTaskExecutionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskExecutionArn.ValueEquals(other.TaskExecutionArn)
            && Status.ValueEquals(other.Status)
            && Options.ValueEquals(other.Options)
            && Excludes.ValueEquals(other.Excludes)
            && Includes.ValueEquals(other.Includes)
            && ManifestConfig.ValueEquals(other.ManifestConfig)
            && StartTime.ValueEquals(other.StartTime)
            && EstimatedFilesToTransfer.ValueEquals(other.EstimatedFilesToTransfer)
            && EstimatedBytesToTransfer.ValueEquals(other.EstimatedBytesToTransfer)
            && FilesTransferred.ValueEquals(other.FilesTransferred)
            && BytesWritten.ValueEquals(other.BytesWritten)
            && BytesTransferred.ValueEquals(other.BytesTransferred)
            && BytesCompressed.ValueEquals(other.BytesCompressed)
            && Result.ValueEquals(other.Result)
            && TaskReportConfig.ValueEquals(other.TaskReportConfig)
            && FilesDeleted.ValueEquals(other.FilesDeleted)
            && FilesSkipped.ValueEquals(other.FilesSkipped)
            && FilesVerified.ValueEquals(other.FilesVerified)
            && ReportResult.ValueEquals(other.ReportResult)
            && EstimatedFilesToDelete.ValueEquals(other.EstimatedFilesToDelete)
            && TaskMode.ValueEquals(other.TaskMode)
            && FilesPrepared.ValueEquals(other.FilesPrepared)
            && FilesListed.ValueEquals(other.FilesListed)
            && FilesFailed.ValueEquals(other.FilesFailed)
            && EstimatedFoldersToDelete.ValueEquals(other.EstimatedFoldersToDelete)
            && EstimatedFoldersToTransfer.ValueEquals(other.EstimatedFoldersToTransfer)
            && FoldersSkipped.ValueEquals(other.FoldersSkipped)
            && FoldersPrepared.ValueEquals(other.FoldersPrepared)
            && FoldersTransferred.ValueEquals(other.FoldersTransferred)
            && FoldersVerified.ValueEquals(other.FoldersVerified)
            && FoldersDeleted.ValueEquals(other.FoldersDeleted)
            && FoldersListed.ValueEquals(other.FoldersListed)
            && FoldersFailed.ValueEquals(other.FoldersFailed)
            && LaunchTime.ValueEquals(other.LaunchTime)
            && EndTime.ValueEquals(other.EndTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskExecutionArn);
        hash.AddValue(Status);
        hash.AddValue(Options);
        hash.AddValue(Excludes);
        hash.AddValue(Includes);
        hash.AddValue(ManifestConfig);
        hash.AddValue(StartTime);
        hash.AddValue(EstimatedFilesToTransfer);
        hash.AddValue(EstimatedBytesToTransfer);
        hash.AddValue(FilesTransferred);
        hash.AddValue(BytesWritten);
        hash.AddValue(BytesTransferred);
        hash.AddValue(BytesCompressed);
        hash.AddValue(Result);
        hash.AddValue(TaskReportConfig);
        hash.AddValue(FilesDeleted);
        hash.AddValue(FilesSkipped);
        hash.AddValue(FilesVerified);
        hash.AddValue(ReportResult);
        hash.AddValue(EstimatedFilesToDelete);
        hash.AddValue(TaskMode);
        hash.AddValue(FilesPrepared);
        hash.AddValue(FilesListed);
        hash.AddValue(FilesFailed);
        hash.AddValue(EstimatedFoldersToDelete);
        hash.AddValue(EstimatedFoldersToTransfer);
        hash.AddValue(FoldersSkipped);
        hash.AddValue(FoldersPrepared);
        hash.AddValue(FoldersTransferred);
        hash.AddValue(FoldersVerified);
        hash.AddValue(FoldersDeleted);
        hash.AddValue(FoldersListed);
        hash.AddValue(FoldersFailed);
        hash.AddValue(LaunchTime);
        hash.AddValue(EndTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
