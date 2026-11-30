<p align="center">
  <img src="webfitness-banner.svg" alt="WebFitness 2.0 banner with the smiling green dumbbell mascot" width="100%">
</p>

<h1 align="center">WebFitness 2.0</h1>

<p align="center">
  <b>From my first C# class project to a mobile-friendly fitness journal.</b><br>
  C# · .NET 10 · Blazor WebAssembly
</p>

<p align="center">
  <a href="https://github.com/Kenyang1/WebFitness">Original WinForms project</a> ·
  <a href="#before-and-after">Before and after</a> ·
  <a href="#run-the-workout-journal-locally">Run locally</a>
</p>

## Why I rebuilt it

WebFitness was my first class project using C#. The original was a Windows Forms app for tracking fitness and daily habits. I wanted to revisit it with what I’d learned since that class: build around smaller screens, make the common actions easier to find, and show progress without making users dig through their logs.

I kept C# and the original idea, but rebuilt the interface for the browser. A small set of navigation groups replaced the desktop form layout, a glanceable dashboard brought the most important numbers together, and the green dumbbell gave the redesign a personality of its own.

<img src="app/wwwroot/mascot.svg" alt="The green WebFitness dumbbell mascot smiling" width="120" align="right">

### Meet the dumbbell

The dumbbell is your workout buddy. In the redesigned preview, it gets focused when you log a workout, looks sleepy on the Sleep screen, and smiles when you hit your water goal.

## Before and after

<table>
<tr><th width="63%">Before · WebFitness 1.0</th><th width="37%">After · WebFitness 2.0</th></tr>
<tr>
<td valign="top"><a href="webfitness-1-winforms.webp"><img src="webfitness-1-winforms.webp" alt="Original C# WinForms Goals Dashboard with progress bars for sleep, water and calories and a body-weight gauge" width="100%"></a><br><b>Windows desktop.</b> Original Goals Dashboard from the 2024 WinForms designer.</td>
<td valign="top"><a href="webfitness-2-mobile.webp"><img src="webfitness-2-mobile.webp" alt="The redesigned WebFitness 2.0 mobile dashboard with the dumbbell mascot, workout totals and exercise progress chart" width="210"></a><br><b>Mobile web.</b> The redesigned app running in a browser, shown with sample data.</td>
</tr>
</table>

| | WebFitness 1.0 | WebFitness 2.0 redesign |
| --- | --- | --- |
| Interface | C# Windows Forms | Responsive C# / Blazor WebAssembly |
| Tracking | Dedicated forms for water, calories, sleep and exercise | Grouped trackers with daily goals, history and a water droplet that fills as you log |
| Workouts | Timed exercise entries | Workout sessions with sets, reps, weight and lift progress charts |
| Visual design | Dark desktop dashboard and progress gauges | Green accents, a mobile layout and a mascot that reacts to your progress |

## Run the workout journal locally

The code currently checked into this repo is the initial workout-journal build. The screenshots and comparison above show the later redesign, which is hosted as a separate private preview. The local build supports workout sessions, sets, reps, history and lift charts.

With the .NET 10 SDK installed:

```bash
cd app
dotnet restore
dotnet run
```

Open the local address printed in your terminal. The app starts with sample workouts. Changes are stored in that browser, so the local journal doesn’t need an account, API or database.
