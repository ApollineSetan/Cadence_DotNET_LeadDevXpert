using Microsoft.AspNetCore.Identity;

namespace MusicoSaaS.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
    public bool IsPremium { get; set; } = false;
}