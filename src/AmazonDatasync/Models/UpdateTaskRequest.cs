using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record UpdateTaskRequest
{
    /// <summary>
    /// Specifies the ARN of the task that you want to update.
    /// </summary>
    [JsonPropertyName("TaskArn")]
    public required string TaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Options")]
    public Options? Options { get; init; }

    /// <summary>
    /// Specifies exclude filters that define the files, objects, and folders in your source location that you don't want DataSync to transfer. For more information and examples, see Specifying what DataSync transfers by using filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Excludes")]
    public IReadOnlyList<FilterRule>? Excludes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schedule")]
    public TaskSchedule? Schedule { get; init; }

    /// <summary>
    /// Specifies the name of your task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of an Amazon CloudWatch log group for monitoring your task. For Enhanced mode tasks, you must use /aws/datasync as your log group name. For example: arn:aws:logs:us-east-1:111222333444:log-group:/aws/datasync:* For more information, see Monitoring data transfers with CloudWatch Logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogGroupArn")]
    public string? CloudWatchLogGroupArn { get; init; }

    /// <summary>
    /// Specifies include filters define the files, objects, and folders in your source location that you want DataSync to transfer. For more information and examples, see Specifying what DataSync transfers by using filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Includes")]
    public IReadOnlyList<FilterRule>? Includes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestConfig")]
    public ManifestConfig? ManifestConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskReportConfig")]
    public TaskReportConfigAwsDataSyncOperationsApi? TaskReportConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskArn.ValueEquals(other.TaskArn)
            && Options.ValueEquals(other.Options)
            && Excludes.ValueEquals(other.Excludes)
            && Schedule.ValueEquals(other.Schedule)
            && Name.ValueEquals(other.Name)
            && CloudWatchLogGroupArn.ValueEquals(other.CloudWatchLogGroupArn)
            && Includes.ValueEquals(other.Includes)
            && ManifestConfig.ValueEquals(other.ManifestConfig)
            && TaskReportConfig.ValueEquals(other.TaskReportConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskArn);
        hash.AddValue(Options);
        hash.AddValue(Excludes);
        hash.AddValue(Schedule);
        hash.AddValue(Name);
        hash.AddValue(CloudWatchLogGroupArn);
        hash.AddValue(Includes);
        hash.AddValue(ManifestConfig);
        hash.AddValue(TaskReportConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
