using System;
using System.Text.Json.Serialization;
using AmazonDatasync.Core.Enum;

namespace AmazonDatasync.Models.Enums;

/// <summary>
/// Specifies one of the following task modes for your data transfer: ENHANCED - Transfer virtually unlimited numbers of objects with higher performance than Basic mode. Enhanced mode tasks optimize the data transfer process by listing, preparing, transferring, and verifying data in parallel. Enhanced mode is currently available for all transfers except those that use Amazon S3 on Outposts. To create an Enhanced mode task, the IAM role that you use to call the CreateTask operation must have the iam:CreateServiceLinkedRole permission. BASIC (default) - Transfer files or objects between Amazon Web S
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskMode>))]
public sealed class TaskMode : OpenStringEnum<TaskMode>
{
    private TaskMode(string value) : base(value)
    {
    }

    public static readonly TaskMode Basic = new("BASIC");

    public static readonly TaskMode Enhanced = new("ENHANCED");

    public TResult Match<TResult>(Func<TResult> onBasic, Func<TResult> onEnhanced, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Basic => onBasic(),
            _ when this == Enhanced => onEnhanced(),
            _ => otherwise(Value)
        };

    public void Match(Action onBasic, Action onEnhanced, Action<string> otherwise)
    {
        if (this == Basic) onBasic();
        else if (this == Enhanced) onEnhanced();
        else otherwise(Value);
    }
}
