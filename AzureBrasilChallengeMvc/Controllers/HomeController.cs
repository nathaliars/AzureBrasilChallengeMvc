using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AzureBrasilChallengeMvc.Models;

namespace AzureBrasilChallengeMvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        //Se usuário estiver autenticado, redireciona para o Dashboard
        if (User.Identity?.IsAuthenticated ?? false)
        {
            return RedirectToAction("Index", "Dashboard");
        }
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}