using Microsoft.Graph;

namespace AzureBrasilChallengeMvc.Models;

public record SignInLogViewModel
{
    public string? UserDisplayName { get; init; }
    public string? Status { get; init; }
    public DateTime? CreatedDateTime { get; init; }
    
    public string? Location { get; init; }
    public string? IpAddress { get; init; }


    // Preenche o ViewModel com dados do log de signIn
    public static SignInLogViewModel FromGraphSignIn(SignIn signIn)
    {
        var city = signIn.Location?.City;
        var country = signIn.Location?.CountryOrRegion;
        var location = !string.IsNullOrEmpty(city) && !string.IsNullOrEmpty(country)
            ? $"{city}, {country}"
            : city ?? country; 
        
        return new SignInLogViewModel
        {
            UserDisplayName = signIn.UserDisplayName,
            Status = signIn.Status?.ErrorCode?.ToString(),
            CreatedDateTime = signIn.CreatedDateTime?.DateTime,
            Location = location,
            IpAddress = signIn.IpAddress
        };
    }
}

