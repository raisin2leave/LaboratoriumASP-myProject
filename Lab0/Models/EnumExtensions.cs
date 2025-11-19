using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Linq;

namespace Lab0.Models;

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum enumValue)
    {
        // 1. Get the MemberInfo, using FirstOrDefault() to avoid crash if attribute is missing
        var memberInfo = enumValue.GetType()
            .GetMember(enumValue.ToString())
            .FirstOrDefault(); // <-- Changed from .First()

        // 2. If memberInfo is null (which shouldn't happen for a valid enum value), return ToString()
        if (memberInfo == null)
        {
            return enumValue.ToString();
        }

        // 3. Get the DisplayAttribute safely
        var displayAttribute = memberInfo.GetCustomAttribute<DisplayAttribute>();

        // 4. Return the DisplayName or fall back to the string value
        return displayAttribute?.GetName() ?? enumValue.ToString(); 
    }
}