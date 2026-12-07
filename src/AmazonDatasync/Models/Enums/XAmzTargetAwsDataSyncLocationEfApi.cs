using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationEfApi>))]
public sealed class XAmzTargetAwsDataSyncLocationEfApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationEfApi>
{
    private XAmzTargetAwsDataSyncLocationEfApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationEfApi FmrsServiceCreateLocationEfs = new(
        "FmrsService.CreateLocationEfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationEfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationEfs => onFmrsServiceCreateLocationEfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationEfs, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationEfs) onFmrsServiceCreateLocationEfs();
        else otherwise(Value);
    }
}
