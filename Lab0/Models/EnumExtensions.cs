using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Linq;

namespace Lab0.Models;

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum enumValue)
    {
        var memberInfo = enumValue.GetType()
            .GetMember(enumValue.ToString())
            .FirstOrDefault(); // <-- Changed from .First()
        
        if (memberInfo == null)
        {
            return enumValue.ToString();
        }
        
        var displayAttribute = memberInfo.GetCustomAttribute<DisplayAttribute>();
        
        return displayAttribute?.GetName() ?? enumValue.ToString(); 
    }
}