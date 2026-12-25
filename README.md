# WeatherMVC

A small ASP.NET Core MVC app that lists the weather for a few cities and shows details for each one. The data is hard-coded sample data, not live weather.

## Features

- City cards showing name, time and temperature (°F)
- Card colour based on temperature
- Details page for each city
- Message for an unknown city code

## Routes

| URL | Action | View |
|---|---|---|
| `/` | `CitiesDetails` | `Views/Weather/CitiesDetails.cshtml` |
| `/weather/{cityCode}` | `City` | `Views/Weather/City.cshtml` |

City codes are case-sensitive: `LDN` (London), `NYC` (New York City), `PAR` (Paris).

## Temperature colours

| Temperature (°F) | Colour |
|---|---|
| Below 44 | Blue |
| 44 to 74 | Green |
| 75 and above | Orange |

## Project structure

```
WeatherMVC/
├── Controllers/
│   └── WeatherController.cs
├── Models/
│   └── CityWeather.cs
├── Views/
│   ├── Weather/
│   │   ├── CitiesDetails.cshtml
│   │   └── City.cshtml
│   └── _ViewImports.cshtml
├── wwwroot/
│   └── StyleSheet.css
└── Program.cs
```

## Getting started

**Requirement:** the .NET SDK version targeted by the project.

```bash
cd WeatherMVC
dotnet run
```

Then open the URL shown in the terminal.

## Concepts practised

- Attribute routing with route parameters
- Passing data through `ViewBag` and a strongly typed model
- Razor syntax, loops, conditionals and local functions
- Default view lookup by action name
