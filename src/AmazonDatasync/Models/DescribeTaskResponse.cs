using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record DescribeTaskResponse
{
    /// <summary>
    /// The ARN of your task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskArn")]
    public string? TaskArn { get; init; }

    /// <summary>
    /// The status of your task. For information about what each status means, see Task statuses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusDescribeTaskResponse? Status { get; init; }

    /// <summary>
    /// The name of your task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The ARN of the most recent task execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentTaskExecutionArn")]
    public string? CurrentTaskExecutionArn { get; init; }

    /// <summary>
    /// The ARN of your transfer's source location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceLocationArn")]
    public string? SourceLocationArn { get; init; }

    /// <summary>
    /// The ARN of your transfer's destination location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationLocationArn")]
    public string? DestinationLocationArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Amazon CloudWatch log group for monitoring your task. For more information, see Monitoring data transfers with CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogGroupArn")]
    public string? CloudWatchLogGroupArn { get; init; }

    /// <summary>
    /// The ARNs of the network interfaces that DataSync created for your source location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceNetworkInterfaceArns")]
    public IReadOnlyList<string>? SourceNetworkInterfaceArns { get; init; }

    /// <summary>
    /// The ARNs of the network interfaces that DataSync created for your destination location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationNetworkInterfaceArns")]
    public IReadOnlyList<string>? DestinationNetworkInterfaceArns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public Options? Options { get; init; }

    /// <summary>
    /// The exclude filters that define the files, objects, and folders in your source location that you don't want DataSync to transfer. For more information and examples, see Specifying what DataSync transfers by using filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Excludes")]
    public IReadOnlyList<FilterRule>? Excludes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schedule")]
    public TaskSchedule? Schedule { get; init; }

    /// <summary>
    /// If there's an issue with your task, you can use the error code to help you troubleshoot the problem. For more information, see Troubleshooting issues with DataSync transfers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// If there's an issue with your task, you can use the error details to help you troubleshoot the problem. For more information, see Troubleshooting issues with DataSync transfers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorDetail")]
    public string? ErrorDetail { get; init; }

    /// <summary>
    /// The time that the task was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The include filters that define the files, objects, and folders in your source location that you want DataSync to transfer. For more information and examples, see Specifying what DataSync transfers by using filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Includes")]
    public IReadOnlyList<FilterRule>? Includes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestConfig")]
    public ManifestConfig? ManifestConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskReportConfig")]
    public TaskReportConfig? TaskReportConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleDetails")]
    public TaskScheduleDetails? ScheduleDetails { get; init; }

    /// <summary>
    /// The task mode that you're using. For more information, see Choosing a task mode for your data transfer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskMode")]
    public TaskModeVariantXvirzk? TaskMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeTaskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskArn.ValueEquals(other.TaskArn)
            && Status.ValueEquals(other.Status)
            && Name.ValueEquals(other.Name)
            && CurrentTaskExecutionArn.ValueEquals(other.CurrentTaskExecutionArn)
            && SourceLocationArn.ValueEquals(other.SourceLocationArn)
            && DestinationLocationArn.ValueEquals(other.DestinationLocationArn)
            && CloudWatchLogGroupArn.ValueEquals(other.CloudWatchLogGroupArn)
            && SourceNetworkInterfaceArns.ValueEquals(other.SourceNetworkInterfaceArns)
            && DestinationNetworkInterfaceArns.ValueEquals(other.DestinationNetworkInterfaceArns)
            && Options.ValueEquals(other.Options)
            && Excludes.ValueEquals(other.Excludes)
            && Schedule.ValueEquals(other.Schedule)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && ErrorDetail.ValueEquals(other.ErrorDetail)
            && CreationTime.ValueEquals(other.CreationTime)
            && Includes.ValueEquals(other.Includes)
            && ManifestConfig.ValueEquals(other.ManifestConfig)
            && TaskReportConfig.ValueEquals(other.TaskReportConfig)
            && ScheduleDetails.ValueEquals(other.ScheduleDetails)
            && TaskMode.ValueEquals(other.TaskMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskArn);
        hash.AddValue(Status);
        hash.AddValue(Name);
        hash.AddValue(CurrentTaskExecutionArn);
        hash.AddValue(SourceLocationArn);
        hash.AddValue(DestinationLocationArn);
        hash.AddValue(CloudWatchLogGroupArn);
        hash.AddValue(SourceNetworkInterfaceArns);
        hash.AddValue(DestinationNetworkInterfaceArns);
        hash.AddValue(Options);
        hash.AddValue(Excludes);
        hash.AddValue(Schedule);
        hash.AddValue(ErrorCode);
        hash.AddValue(ErrorDetail);
        hash.AddValue(CreationTime);
        hash.AddValue(Includes);
        hash.AddValue(ManifestConfig);
        hash.AddValue(TaskReportConfig);
        hash.AddValue(ScheduleDetails);
        hash.AddValue(TaskMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
