using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationFsxWindowApi>))]
public sealed class XAmzTargetAwsDataSyncLocationFsxWindowApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationFsxWindowApi>
{
    private XAmzTargetAwsDataSyncLocationFsxWindowApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationFsxWindowApi FmrsServiceCreateLocationFsxWindows = new(
        "FmrsService.CreateLocationFsxWindows");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationFsxWindows,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationFsxWindows => onFmrsServiceCreateLocationFsxWindows(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationFsxWindows, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationFsxWindows) onFmrsServiceCreateLocationFsxWindows();
        else otherwise(Value);
    }
}
