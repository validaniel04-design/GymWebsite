using System;
using GymWebsite.Module.Models;
using OrchardCore.ContentManagement;
using YesSql.Indexes;

namespace GymWebsite.Module.Indexes;

public class PersonPartIndex : MapIndex
{
    public string? ContentItemId { get; set; }
    public DateTime? BirthDate { get; set; }
    public Handedness Handedness { get; set; }
}

public class PersonPartIndexProvider : IndexProvider<ContentItem>
{
    public override void Describe(DescribeContext<ContentItem> context)
    {
        context.For<PersonPartIndex>()
            .Map(contentItem =>
            {
                var personPart = contentItem.As<PersonPart>();
                if (personPart == null)
                {
                    return null;
                }

                return new PersonPartIndex
                {
                    ContentItemId = contentItem.ContentItemId,
                    BirthDate = personPart.BirthDate,
                    Handedness = personPart.Handedness
                };
            });
    }
}