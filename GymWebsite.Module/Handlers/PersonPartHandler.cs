using System.Threading.Tasks;
using GymWebsite.Module.Models;
using OrchardCore.ContentManagement.Handlers;

namespace GymWebsite.Module.Handlers;

public class PersonPartHandler : ContentPartHandler<PersonPart>
{
    public override Task UpdatedAsync(UpdateContentContext context, PersonPart part)
    {
        if (!string.IsNullOrWhiteSpace(part.Name))
        {
            context.ContentItem.DisplayText = part.Name;
        }

        return Task.CompletedTask;
    }
}