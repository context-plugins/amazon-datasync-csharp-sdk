using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTasks>))]
public sealed class XAmzTargetListTasks : OpenStringEnum<XAmzTargetListTasks>
{
    private XAmzTargetListTasks(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTasks FmrsServiceListTasks = new("FmrsService.ListTasks");

    public TResult Match<TResult>(Func<TResult> onFmrsServiceListTasks, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FmrsServiceListTasks => onFmrsServiceListTasks(),
            _ => otherwise(Value)
        };

    public void Match(Action onFmrsServiceListTasks, Action<string> otherwise)
    {
        if (this == FmrsServiceListTasks) onFmrsServiceListTasks();
        else otherwise(Value);
    }
}
