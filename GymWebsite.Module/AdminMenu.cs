using System;
using System.Threading.Tasks;
using GymWebsite.Module.Permissions;
using Microsoft.Extensions.Localization;
using OrchardCore.Navigation;

namespace GymWebsite.Module;

public class AdminMenu : INavigationProvider
{
    private readonly IStringLocalizer S;

    public AdminMenu(IStringLocalizer<AdminMenu> localizer)
    {
        S = localizer;
    }

    public ValueTask BuildNavigationAsync(string name, NavigationBuilder builder)
    {
        if (!string.Equals(name, "admin", StringComparison.OrdinalIgnoreCase))
        {
            return ValueTask.CompletedTask;
        }

        builder
            .Add(S["Váli Gym"], "1.5", gym => gym
                .AddClass("valigym").Id("valigym")
                .Add(S["Edzők & Személyek"], "1", item => item
                    .Action("Index", "PersonAdmin", new { area = "GymWebsite.Module" })
                    .Permission(PersonPagePermissions.ManagePersonPages)
                    .LocalNav()
                )
            );

        return ValueTask.CompletedTask;
    }
}