# Blazor Minimal Demo

Minimal Blazor sample demonstrating component routing, layout composition, and a small `GameSummary` model to illustrate common component-to-model patterns.

## Quickstart

Prerequisites: .NET SDK (install the version you target; .NET 7/8/10 are common).

From the project folder run:

```powershell
dotnet build
dotnet run
```

Open the URL shown in the console (usually `https://localhost:5001` or `http://localhost:5000`).

## Project structure

- `Components/` — Razor components and layout files
- `Pages/` — Page components (Home, NotFound, Error)
- `Models/` — Simple model(s) such as `GameSummary.cs`
- `wwwroot/` — Static assets and CSS

## Notes

- This repository is intended as a small learning/demo project and starting point for Blazor component routing and layout patterns.
- Use it to experiment with `Router`, `RouteView`, `LayoutView`, and basic component wiring.

## License

This sample can be published under the MIT License. Replace or add a `LICENSE` file as needed.
