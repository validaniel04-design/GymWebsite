using System;
using OrchardCore.ContentFields.Fields;
using OrchardCore.ContentManagement;

namespace GymWebsite.Module.Models;

public enum Handedness
{
    Right,
    Left
}

public class PersonPart : ContentPart
{
    public string? Name { get; set; }
    public Handedness Handedness { get; set; }
    public DateTime? BirthDate { get; set; }
    public TextField Biography { get; set; } = new();
}