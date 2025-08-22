using AzureBrasilChallengeMvc.Interfaces;
using AzureBrasilChallengeMvc.Models;
using Microsoft.Graph;

namespace AzureBrasilChallengeMvc.Services;

public class TenantService(GraphServiceClient graphClient) : ITenantService
{
    //Perfil do usuário logado
    public async Task<UserViewModel> GetCurrentUserAsync()
    {
        var user = await graphClient.Me.Request().GetAsync();
        return UserViewModel.FromGraphUser(user);
    }
    
    public async Task<IEnumerable<UserViewModel>> GetTenantUsersAsync()
    {
        var users = new List<User>();
    
        // Pega a primeira página de usuários
        var page = await graphClient.Users.Request().GetAsync();
        users.AddRange(page.CurrentPage);

        // Lida com a paginação para pegar todos os usuários (ideal seria paginar)
        while (page.NextPageRequest != null)
        {
            page = await page.NextPageRequest.GetAsync();
            users.AddRange(page.CurrentPage);
        }
    
        // Converte a lista de objetos do Graph para a lista de ViewModels
        return users.Select(UserViewModel.FromGraphUser).ToList();
    }
    
    public async Task<IEnumerable<GroupViewModel>> GetTenantGroupsAsync()
    {
        var groups = new List<Group>();
        
        // Pega a primeira página de grupos
        var page = await graphClient.Groups.Request().GetAsync();
        groups.AddRange(page.CurrentPage);

        // Lida com a paginação para pegar todos os grupos (ideal seria paginar)
        while (page.NextPageRequest != null)
        {
            page = await page.NextPageRequest.GetAsync();
            groups.AddRange(page.CurrentPage);
        }

        return groups.Select(GroupViewModel.FromGraphGroup).ToList();
    }

    public async Task<IEnumerable<SignInLogViewModel>> GetTenantSignInsAsync()
    {
        //Busca apenas as últimas 50 tentativas de login
        var signIns = await graphClient.AuditLogs.SignIns.Request().Top(50).GetAsync();
        return signIns.Select(SignInLogViewModel.FromGraphSignIn).ToList();
    }
}