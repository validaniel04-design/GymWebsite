using System;
using System.Threading.Tasks;
using GymWebsite.Module.Indexes;
using GymWebsite.Module.Models;
using OrchardCore.ContentFields.Fields;
using OrchardCore.ContentFields.Settings;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.ContentManagement.Metadata.Settings;
using OrchardCore.Data.Migration;
using YesSql.Sql;

namespace GymWebsite.Module.Migrations;

public class PersonMigrations : DataMigration
{
    private readonly IContentDefinitionManager _contentDefinitionManager;

    public PersonMigrations(IContentDefinitionManager contentDefinitionManager)
    {
        _contentDefinitionManager = contentDefinitionManager;
    }

    public async Task<int> CreateAsync()
    {
        // 1. PersonPart definiálása és a Biography mező hozzáadása
        await _contentDefinitionManager.AlterPartDefinitionAsync(nameof(PersonPart), part => part
            .Attachable()
            .WithDescription("Provides personal details such as name, handedness, birth date, and biography.")
            .WithField(nameof(PersonPart.Biography), field => field
                .OfType(nameof(TextField))
                .WithDisplayName("Biography")
                .WithEditor("Standard")
            )
        );

        // 2. PersonPage tartalomtípus létrehozása
        await _contentDefinitionManager.AlterTypeDefinitionAsync("PersonPage", type => type
            .Creatable()
            .Listable()
            .Securable()
            .Draftable()
            .Versionable()
            .WithPart("TitlePart")
            .WithPart(nameof(PersonPart))
            .WithPart("CommonPart")
        );

        return 1;
    }

    // 2. verziójú migráció: PersonWidget
    public async Task<int> UpdateFrom1Async()
    {
        await _contentDefinitionManager.AlterTypeDefinitionAsync("PersonWidget", type => type
            .Stereotype("Widget")
            .Securable()
            .WithPart("CommonPart")
            .WithPart(nameof(PersonPart))
        );

        return 2;
    }

    // 3. verziójú migráció: PersonPartIndex tábla létrehozása
    public async Task<int> UpdateFrom2Async()
    {
        await SchemaBuilder.CreateMapIndexTableAsync<PersonPartIndex>(table => table
            .Column<DateTime>(nameof(PersonPartIndex.BirthDate))
            .Column<int>(nameof(PersonPartIndex.Handedness))
        );

        await SchemaBuilder.AlterIndexTableAsync<PersonPartIndex>(table => table
            .CreateIndex("IDX_PersonPartIndex_BirthDate", nameof(PersonPartIndex.BirthDate))
        );

        return 3;
    }

    // 4. verziójú migráció: ContentItemId oszlop hozzáadása a PersonPartIndex táblához
    public async Task<int> UpdateFrom3Async()
    {
        await SchemaBuilder.AlterIndexTableAsync<PersonPartIndex>(table => table
            .AddColumn<string>(nameof(PersonPartIndex.ContentItemId), column => column.WithLength(26))
        );

        return 4;
    }
}