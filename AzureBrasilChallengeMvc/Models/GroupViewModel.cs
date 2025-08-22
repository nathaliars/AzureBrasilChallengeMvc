using Microsoft.Graph;

namespace AzureBrasilChallengeMvc.Models;

public record GroupViewModel
{
    public string? DisplayName { get; init; }
    public string? Description { get; init; }

    // Preenche o ViewModel com dados do group
    public static GroupViewModel FromGraphGroup(Group group)
    {
        return new GroupViewModel
        {
            DisplayName = group.DisplayName,
            Description = group.Description,
        };
    }
}