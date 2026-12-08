using System;
using GymWebsite.Module.Models;

namespace GymWebsite.Module.ViewModels;

public class PersonPartViewModel
{
    public string? Name { get; set; }
    public Handedness Handedness { get; set; }
    public DateTime? BirthDate { get; set; }
}