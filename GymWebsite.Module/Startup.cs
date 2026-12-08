using GymWebsite.Module.Drivers;
using GymWebsite.Module.Events;
using GymWebsite.Module.Filters;
using GymWebsite.Module.Handlers;
using GymWebsite.Module.Indexes;
using GymWebsite.Module.Migrations;
using GymWebsite.Module.Models;
using GymWebsite.Module.Permissions;
using GymWebsite.Module.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using OrchardCore.BackgroundTasks;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.Data;
using OrchardCore.Data.Migration;
using OrchardCore.Modules;
using OrchardCore.Navigation;
using OrchardCore.Security.Permissions;
using OrchardCore.Users.Events;

namespace GymWebsite.Module;

public class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        // Migráció regisztrálása
        services.AddDataMigration<PersonMigrations>();

        // PersonPart, Display Driver és a Handler regisztrálása
        services.AddContentPart<PersonPart>()
            .UseDisplayDriver<PersonPartDisplayDriver>()
            .AddHandler<PersonPartHandler>();

        // IndexProvider regisztrálása a YesSql lekérdezésekhez
        services.AddIndexProvider<PersonPartIndexProvider>();

        // Globális ShapeInjectionFilter
        services.Configure<MvcOptions>(options =>
        {
            options.Filters.Add<ShapeInjectionFilter>();
        });

        // 34. videó: Bejelentkezési eseménykezelő regisztrálása
        services.AddScoped<ILoginFormEvent, LoginGreeting>();

        // 36. videó: Egyedi jogosultságok regisztrálása
        services.AddScoped<IPermissionProvider, PersonPagePermissions>();

        // 37. videó: Admin menü regisztrálása
        services.AddScoped<INavigationProvider, AdminMenu>();

        // 38. videó: Background task regisztrálása singletonként
        services.AddSingleton<IBackgroundTask, DemoBackgroundTask>();
    }
}