using Microsoft.Graph;
using System.Security.Claims;

namespace AzureBrasilChallengeMvc.Models;

public record UserViewModel
{
    public string? DisplayName { get; init; }
    public string? Email { get; init; }
    public string? JobTitle { get; init; }
    public string? Department { get; init; }

    // Preenche o ViewModel com dados do user
    public static UserViewModel FromGraphUser(User user)
    {
        return new UserViewModel
        {
            DisplayName = user.DisplayName,
            Email = user.Mail ?? user.UserPrincipalName,
            JobTitle = user.JobTitle,
            Department = user.Department
        };
    }
    
    public static UserViewModel FromClaimsUser(ClaimsPrincipal? user)
    {
        return new UserViewModel
        {
            DisplayName = user?.FindFirst("name")?.Value ?? user?.FindFirst(ClaimTypes.Name)?.Value,
            Email = user?.FindFirst("preferred_username")?.Value ?? user?.FindFirst(ClaimTypes.Email)?.Value,
        };
    }
}
