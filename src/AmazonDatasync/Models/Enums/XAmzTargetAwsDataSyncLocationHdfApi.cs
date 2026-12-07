using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsDataSyncLocationHdfApi>))]
public sealed class XAmzTargetAwsDataSyncLocationHdfApi : OpenStringEnum<XAmzTargetAwsDataSyncLocationHdfApi>
{
    private XAmzTargetAwsDataSyncLocationHdfApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsDataSyncLocationHdfApi FmrsServiceCreateLocationHdfs = new(
        "FmrsService.CreateLocationHdfs");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceCreateLocationHdfs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceCreateLocationHdfs => onFmrsServiceCreateLocationHdfs(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceCreateLocationHdfs, Action<string> otherwise)
    {
        if (this == FmrsServiceCreateLocationHdfs) onFmrsServiceCreateLocationHdfs();
        else otherwise(Value);
    }
}
