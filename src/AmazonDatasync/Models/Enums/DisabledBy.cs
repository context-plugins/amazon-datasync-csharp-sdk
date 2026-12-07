using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Indicates how your task schedule was disabled. USER - Your schedule was manually disabled by using the UpdateTask operation or DataSync console. SERVICE - Your schedule was automatically disabled by DataSync because the task failed repeatedly with the same error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DisabledBy>))]
public sealed class DisabledBy : OpenStringEnum<DisabledBy>
{
    private DisabledBy(string value) : base(value)
    {
    }

    public static readonly DisabledBy User = new("USER");

    public static readonly DisabledBy Service = new("SERVICE");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onService, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Service => onService(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onService, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Service) onService();
        else otherwise(Value);
    }
}
