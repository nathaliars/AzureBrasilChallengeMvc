using AzureBrasilChallengeMvc.Models;
using Microsoft.Graph;

namespace AzureBrasilChallengeMvc.Interfaces;

public interface ITenantService
{
    Task<UserViewModel> GetCurrentUserAsync();
    Task<IEnumerable<UserViewModel>> GetTenantUsersAsync();
    Task<IEnumerable<GroupViewModel>> GetTenantGroupsAsync();
    Task<IEnumerable<SignInLogViewModel>> GetTenantSignInsAsync();
}