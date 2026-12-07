using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationNfApi>))]
public sealed class XAmzTargetAwsDataSyncLocationNfApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationNfApi>
{
    private XAmzTargetAwsDataSyncLocationNfApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationNfApi FmrsServiceCreateLocationNfs = new(
        "FmrsService.CreateLocationNfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationNfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationNfs => onFmrsServiceCreateLocationNfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationNfs, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationNfs) onFmrsServiceCreateLocationNfs();
        else otherwise(Value);
    }
}
