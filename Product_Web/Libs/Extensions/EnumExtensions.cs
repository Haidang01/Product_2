using System;
using System.ComponentModel;
using System.Reflection;

namespace Libs.Extensions;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value), "Enum value cannot be null.");
        }

        var fieldInfo = value.GetType().GetField(value.ToString());

        if (fieldInfo == null)
        {
            throw new InvalidOperationException($"Field not found for enum value {value}.");
        }

        var descriptionAttribute = fieldInfo.GetCustomAttribute<DescriptionAttribute>();

        return descriptionAttribute != null ? descriptionAttribute.Description : value.ToString();
    }
}