using AzureBrasilChallengeMvc.Interfaces;
using AzureBrasilChallengeMvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace AzureBrasilChallengeMvc.Controllers;

[Authorize]
[AuthorizeForScopes(ScopeKeySection  = "AzureAd:Scopes")]

public class DashboardController(ITenantService tenantService, IConfiguration configuration) : Controller
{
    public IActionResult Index()
    {
        var tenantId = configuration["AzureAd:TenantId"];
        var user = UserViewModel.FromClaimsUser(User);
        ViewData["TenantId"] = tenantId;
        ViewData["CurrentUser"] = user;
        return View();
    }
    
    // View parcial dos usuários do tenant
    [HttpGet]
    public async Task<IActionResult> GetUsersPartial()
    {
        var users = await tenantService.GetTenantUsersAsync();
        return PartialView("_UsersPartial", users);
    }
    
    // View parcial dos grupos do tenant
    [HttpGet]
    public async Task<IActionResult> GetGroupsPartial()
    {
        var groups = await tenantService.GetTenantGroupsAsync();
        return PartialView("_GroupsPartial", groups);
    }
    
    // View parcial das tentativas de login do tenant
    [HttpGet]
    public async Task<IActionResult> GetSignInsPartial()
    {
        var signIns = await tenantService.GetTenantSignInsAsync();
        return PartialView("_SignInsLogPartial", signIns);
    }
  
}