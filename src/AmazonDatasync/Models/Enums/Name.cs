using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// The name of the filter being used. Each API call supports a list of filters that are available for it. For example, LocationId for ListTasks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name LocationId = new("LocationId");

    public static readonly Name CreationTime = new("CreationTime");

    public TResult Match<TResult>(Func<TResult> onLocationId,
        Func<TResult> onCreationTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LocationId => onLocationId(),
            _ when this == CreationTime => onCreationTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onLocationId, Action onCreationTime, Action<string> otherwise)
    {
        if (this == LocationId) onLocationId();
        else if (this == CreationTime) onCreationTime();
        else otherwise(Value);
    }
}
