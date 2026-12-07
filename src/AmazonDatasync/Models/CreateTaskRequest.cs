using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;
using AmazonDatasync.Models.Enums;

namespace AmazonDatasync.Models;

public record CreateTaskRequest
{
    /// <summary>
    /// Specifies the ARN of your transfer's source location.
    /// </summary>
    [JsonPropertyName("SourceLocationArn")]
    public required string SourceLocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the ARN of your transfer's destination location.
    /// </summary>
    [JsonPropertyName("DestinationLocationArn")]
    public required string DestinationLocationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of an Amazon CloudWatch log group for monitoring your task. For Enhanced mode tasks, you don't need to specify anything. DataSync automatically sends logs to a CloudWatch log group named /aws/datasync.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudWatchLogGroupArn")]
    public string? CloudWatchLogGroupArn { get; init; }

    /// <summary>
    /// Specifies the name of your task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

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
    /// Specifies the tags that you want to apply to your task. Tags are key-value pairs that help you manage, filter, and search for your DataSync resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<TagListEntry>? Tags { get; init; }

    /// <summary>
    /// Specifies include filters that define the files, objects, and folders in your source location that you want DataSync to transfer. For more information and examples, see Specifying what DataSync transfers by using filters.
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

    /// <summary>
    /// Specifies one of the following task modes for your data transfer: ENHANCED - Transfer virtually unlimited numbers of objects with higher performance than Basic mode. Enhanced mode tasks optimize the data transfer process by listing, preparing, transferring, and verifying data in parallel. Enhanced mode is currently available for all transfers except those that use Amazon S3 on Outposts. To create an Enhanced mode task, the IAM role that you use to call the CreateTask operation must have the iam:CreateServiceLinkedRole permission. BASIC (default) - Transfer files or objects between Amazon Web S
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskMode")]
    public TaskMode? TaskMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceLocationArn.ValueEquals(other.SourceLocationArn)
            && DestinationLocationArn.ValueEquals(other.DestinationLocationArn)
            && CloudWatchLogGroupArn.ValueEquals(other.CloudWatchLogGroupArn)
            && Name.ValueEquals(other.Name)
            && Options.ValueEquals(other.Options)
            && Excludes.ValueEquals(other.Excludes)
            && Schedule.ValueEquals(other.Schedule)
            && Tags.ValueEquals(other.Tags)
            && Includes.ValueEquals(other.Includes)
            && ManifestConfig.ValueEquals(other.ManifestConfig)
            && TaskReportConfig.ValueEquals(other.TaskReportConfig)
            && TaskMode.ValueEquals(other.TaskMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceLocationArn);
        hash.AddValue(DestinationLocationArn);
        hash.AddValue(CloudWatchLogGroupArn);
        hash.AddValue(Name);
        hash.AddValue(Options);
        hash.AddValue(Excludes);
        hash.AddValue(Schedule);
        hash.AddValue(Tags);
        hash.AddValue(Includes);
        hash.AddValue(ManifestConfig);
        hash.AddValue(TaskReportConfig);
        hash.AddValue(TaskMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
