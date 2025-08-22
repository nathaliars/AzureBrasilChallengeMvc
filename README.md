# Desafio .NET: Dashboard com Azure Entra ID e Microsoft Graph

Este projeto é uma aplicação web em ASP.NET Core MVC que demonstra um fluxo completo de autenticação e autorização utilizando o **Microsoft Entra ID** (antigo Azure AD). A aplicação se conecta à **Microsoft Graph API** para obter e exibir dados do usuário e da organização.

O projeto foi desenvolvido para atender aos requisitos de um desafio técnico, focando em boas práticas, separação de responsabilidades (MVC, Services) e uma experiência de usuário moderna.

### ⚙️ Funcionalidades

* **Autenticação:** Implementação do fluxo de login com o Azure Entra ID.
* **Controle de Acesso:** Proteção de rotas e páginas usando o atributo `[Authorize]`.
* **Dashboard Dinâmico:** Painel interativo que exibe informações do usuário e da organização.
* **Integração com Microsoft Graph:** Comunicação com a API do Graph para buscar detalhes do perfil do usuário, listas de usuários e grupos do tenant.
* **Carregamento Assíncrono:** Uso de Views Parciais e AJAX para carregar dados de forma dinâmica, garantindo uma melhor performance e experiência do usuário.
* **UI Profissional:** Interface moderna e responsiva desenvolvida com **Bootstrap 5**.
* **Log de Auditoria de Login:** Exibição de tentativas de login recentes do tenant.

---

### 🛠️ Tecnologias Utilizadas

* **Backend:**
    * .NET 8
    * ASP.NET Core MVC & Razor Pages
    * Microsoft Identity Web
    * Microsoft Graph SDK
* **Frontend:**
    * HTML5, CSS3, JavaScript
    * Bootstrap 5
    * jQuery (para chamadas AJAX)
* **Ferramentas:**
    * Rider IDE

---

### 🚀 Pré-requisitos

Para rodar este projeto, você precisará ter instalado:

* [.NET SDK](https://dotnet.microsoft.com/download) (versão 8.0 ou superior)
* [Uma conta do Azure](https://azure.microsoft.com/free/active-directory/) com acesso a um tenant do Entra ID.

### 📝 Configuração do Projeto

Siga estes passos para configurar e executar a aplicação em seu ambiente local.


#### 1. Configuração no `appsettings.json`

Abra o arquivo `appsettings.json` do projeto e preencha os campos com as informações obtidas no Entra ID.

```json
"AzureAd": {
  "Instance": "https://login.microsoftonline.com/",
  "TenantId": "ID_DO_SEU_TENANT",
  "ClientId": "ID_DO_SEU_CLIENTE",
  "ClientSecret": "SEU_SEGREDO_DE_CLIENTE",
}
```

#### 2. Execução do Projeto
Com todas as configurações no lugar, você pode executar o projeto usando o terminal:
```bash
cd .\AzureBrasilChallengeMvc\
dotnet restore
dotnet build
dotnet run
```
