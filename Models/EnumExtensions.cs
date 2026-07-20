using System.ComponentModel.DataAnnotations;

namespace MusicoSaaS.Models;

public static class EnumExtensions
{
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString())[0];
        var attr = member.GetCustomAttributes(typeof(DisplayAttribute), false)
            .FirstOrDefault() as DisplayAttribute;
        return attr?.Name ?? value.ToString();
    }
}