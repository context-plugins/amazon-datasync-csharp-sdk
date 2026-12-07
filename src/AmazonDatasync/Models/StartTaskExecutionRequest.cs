using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Extensions;
using AmazonDatasync.Core.Models;

namespace AmazonDatasync.Models;

public record StartTaskExecutionRequest
{
    /// <summary>
    /// Specifies the Amazon Resource Name (ARN) of the task that you want to start.
    /// </summary>
    [JsonPropertyName("TaskArn")]
    public required string TaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverrideOptions")]
    public Options? OverrideOptions { get; init; }

    /// <summary>
    /// Specifies a list of filter rules that determines which files to include when running a task. The pattern should contain a single filter string that consists of the patterns to include. The patterns are delimited by "|" (that is, a pipe), for example, "/folder1|/folder2".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Includes")]
    public IReadOnlyList<FilterRule>? Includes { get; init; }

    /// <summary>
    /// Specifies a list of filter rules that determines which files to exclude from a task. The list contains a single filter string that consists of the patterns to exclude. The patterns are delimited by "|" (that is, a pipe), for example, "/folder1|/folder2".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Excludes")]
    public IReadOnlyList<FilterRule>? Excludes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManifestConfig")]
    public ManifestConfig? ManifestConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskReportConfig")]
    public TaskReportConfig? TaskReportConfig { get; init; }

    /// <summary>
    /// Specifies the tags that you want to apply to the Amazon Resource Name (ARN) representing the task execution. Tags are key-value pairs that help you manage, filter, and search for your DataSync resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<TagListEntry>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartTaskExecutionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskArn.ValueEquals(other.TaskArn)
            && OverrideOptions.ValueEquals(other.OverrideOptions)
            && Includes.ValueEquals(other.Includes)
            && Excludes.ValueEquals(other.Excludes)
            && ManifestConfig.ValueEquals(other.ManifestConfig)
            && TaskReportConfig.ValueEquals(other.TaskReportConfig)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskArn);
        hash.AddValue(OverrideOptions);
        hash.AddValue(Includes);
        hash.AddValue(Excludes);
        hash.AddValue(ManifestConfig);
        hash.AddValue(TaskReportConfig);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
