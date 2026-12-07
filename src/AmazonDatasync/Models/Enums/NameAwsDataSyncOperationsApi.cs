using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The name of the filter being used. Each API call supports a list of filters that are available for it (for example, LocationType for ListLocations).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NameAwsDataSyncOperationsApi>))]
public sealed class NameAwsDataSyncOperationsApi : OpenStringEnum<NameAwsDataSyncOperationsApi>
{
    private NameAwsDataSyncOperationsApi(string value) : base(value)
    {
    }

    public static readonly NameAwsDataSyncOperationsApi LocationUri = new("LocationUri");

    public static readonly NameAwsDataSyncOperationsApi LocationType = new("LocationType");

    public static readonly NameAwsDataSyncOperationsApi CreationTime = new("CreationTime");

    public TResult Match<TResult>(Func<TResult> onLocationUri,
        Func<TResult> onLocationType,
        Func<TResult> onCreationTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LocationUri => onLocationUri(),
            _ when this == LocationType => onLocationType(),
            _ when this == CreationTime => onCreationTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocationUri, Action onLocationType, Action onCreationTime, Action<string> otherwise)
    {
        if (this == LocationUri) onLocationUri();
        else if (this == LocationType) onLocationType();
        else if (this == CreationTime) onCreationTime();
        else otherwise(Value);
    }
}
