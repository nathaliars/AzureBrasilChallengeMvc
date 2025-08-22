using AzureBrasilChallengeMvc.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web;

namespace AzureBrasilChallengeMvc.Controllers;

[Authorize]
[AuthorizeForScopes(ScopeKeySection  = "AzureAd:Scopes")]
public class ProfileController(ITenantService tenantService)
    : Controller
{
    public async Task<IActionResult> Index()
    {
        var currentUser = await tenantService.GetCurrentUserAsync();
        return View(currentUser);
    }
}