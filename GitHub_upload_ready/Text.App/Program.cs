using Text.Core;

TextBuilder builder = new();

StructuredText document = builder
    .AddHeading("Structured Text Example", 1)
    .AddParagraph("This document demonstrates object-oriented programming.")
    .AddHeading("Main Features", 2)
    .AddParagraph("The system supports different types of text elements.")
    .AddHyperlink("Learn C#", "https://learn.microsoft.com/en-us/dotnet/csharp/")
    .AddImage("Example image", "images/example.png")
    .Build();

Console.WriteLine("=== STRUCTURED TEXT ===");
Console.WriteLine(document.Render());
