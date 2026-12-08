using System.Threading.Tasks;
using GymWebsite.Module.Models;
using GymWebsite.Module.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace GymWebsite.Module.Drivers;

public class PersonPartDisplayDriver : ContentPartDisplayDriver<PersonPart>
{
    public override IDisplayResult Display(PersonPart part, BuildPartDisplayContext context)
    {
        return Initialize<PersonPartViewModel>(GetDisplayShapeType(context), m => BuildViewModel(m, part))
            .Location("Detail", "Content:10")
            .Location("Summary", "Content:10");
    }

    public override IDisplayResult Edit(PersonPart part, BuildPartEditorContext context)
    {
        return Initialize<PersonPartViewModel>(GetEditorShapeType(context), m => BuildViewModel(m, part));
    }

    public override async Task<IDisplayResult> UpdateAsync(PersonPart part, UpdatePartEditorContext context)
    {
        var viewModel = new PersonPartViewModel();

        await context.Updater.TryUpdateModelAsync(viewModel, Prefix);

        part.Name = viewModel.Name;
        part.Handedness = viewModel.Handedness;
        part.BirthDate = viewModel.BirthDate;

        return Edit(part, context);
    }

    private static void BuildViewModel(PersonPartViewModel model, PersonPart part)
    {
        model.Name = part.Name;
        model.Handedness = part.Handedness;
        model.BirthDate = part.BirthDate;
    }
}