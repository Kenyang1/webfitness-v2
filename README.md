# WebFitness 2.0

A browser-based C# workout journal inspired by the [original WebFitness WinForms project](https://github.com/Kenyang1/WebFitness). This is a separate remake, not a replacement for the desktop project.

- Dashboard: workout and set totals, plus up to seven logged training dates for a selected exercise.
- Log workout: enter a session, add exercises and sets, then record reps and weight in pounds.
- History: expand any session to review its sets.
- Try it with fictional sample data, no account. Journal changes live only in the current browser; the reset action restores sample sessions in that browser.

## Develop

Install the .NET 10 SDK, then run:

```sh
cd app
dotnet restore
dotnet run
dotnet publish -c Release
```

The standalone Blazor WebAssembly output is the published `wwwroot` directory. Serve it from the root of a static host. No API, database, or credentials are required.
