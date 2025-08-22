using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;

namespace AzureBrasilChallengeMvc.Controllers;

public class AuthenticationController : Controller
{
    [HttpGet]
    public async Task<IActionResult> Login()
    {
        // Define para onde o usuário será redirecionado após o login
        var authenticationProperties = new AuthenticationProperties 
            { RedirectUri = Url.Action("Index", "Home") };
        // Inicia o processo de login
        await HttpContext.ChallengeAsync(OpenIdConnectDefaults.AuthenticationScheme, authenticationProperties);
        return new EmptyResult();
    }
    
    [HttpGet]
    public IActionResult Logout()
    {
        var authenticationProperties = new AuthenticationProperties 
            { RedirectUri = Url.Action("Index", "Home") };
        //Desloga do Entra ID e redireciona para a Home
        return SignOut(authenticationProperties, 
            OpenIdConnectDefaults.AuthenticationScheme, 
            CookieAuthenticationDefaults.AuthenticationScheme);
    }
}