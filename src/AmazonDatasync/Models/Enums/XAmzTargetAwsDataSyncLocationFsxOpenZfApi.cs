using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationFsxOpenZfApi>))]
public sealed class XAmzTargetAwsDataSyncLocationFsxOpenZfApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationFsxOpenZfApi>
{
    private XAmzTargetAwsDataSyncLocationFsxOpenZfApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationFsxOpenZfApi FmrsServiceCreateLocationFsxOpenZfs = new(
        "FmrsService.CreateLocationFsxOpenZfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationFsxOpenZfs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationFsxOpenZfs => onFmrsServiceCreateLocationFsxOpenZfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationFsxOpenZfs, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationFsxOpenZfs) onFmrsServiceCreateLocationFsxOpenZfs();
        else otherwise(Value);
    }
}
