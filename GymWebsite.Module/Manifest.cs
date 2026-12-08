using OrchardCore.Modules.Manifest;

[assembly: Module(
    Name = "Walley Gym Module",
    Author = "Vali Daniel",
    Website = "https://localhost:5001",
    Version = "1.0.0",
    Description = "Custom business logic and content parts for Walley Gym.",
    Category = "Content Management",
    Dependencies = new[] { "OrchardCore.ContentFields", "OrchardCore.Media" }
)]