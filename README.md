# Graphy

A lightweight, real-time graph `UserControl` for .NET Framework WinForms. Drop it onto any form, call `AddValue(float)` on a timer, and it draws a self-scaling live graph with an optional text overlay.

Used as the live network speed graph in [NetworkMonitor](https://github.com/Carlosky5/NetworkMonitor).

---

## Features

- **Three graph modes:** Line, Fill (solid), and Gradient (transparent-to-opaque vertical fill)
- **Self-scaling:** the peak value in the current window always maps to the top of the graph; all other values scale proportionally
- **Text overlay:** optional top-left label showing the current peak and rolling average (e.g. `DB: 1.23 A: 0.87`)
- **Vertical grid lines** at a configurable interval
- **Peak indicator:** a vertical line marking the highest value's position
- **Index indicator:** marks the rightmost point while the buffer is still filling up
- **GDI-efficient:** all brushes and pens are cached and rebuilt only when their inputs change; rendering is a fixed number of draw calls regardless of graph width
- **Double-buffered** out of the box (set in Designer)
- Targets **.NET Framework 4.7.1**

---

## Building

Must be built with MSBuild (not the `dotnet` CLI) because it targets .NET Framework 4.7.1.

```
msbuild Graphy\Graphy.csproj /p:Configuration=Debug
```

Or open `Graphy.sln` in Visual Studio 2017 or later and build normally.

> **Note:** Only the Debug build is known to work correctly. The Release build has a different API surface due to optimisation differences and is not used by consumers of this library. Always use `Configuration=Debug`.

Output: `Graphy\bin\Debug\Graphy.dll`

---

## Usage

### Add to a project

Reference `Graphy.dll` directly (copy it to a `lib\` folder in your project and set a HintPath). Do not use a ProjectReference across solutions — it causes machine-specific path coupling.

### Add to a form

After referencing the DLL, the `Graphy` control appears in the Visual Studio toolbox. Drag it onto a form or add it in code:

```csharp
var graph = new Graphy.Graphy();
graph.LineColour = Color.Green;
graph.Type       = Graphy.GraphType.Gradient;
graph.PaddingHeight = 0.9f;
graph.OverlayText   = "DB: ";
this.Controls.Add(graph);
```

### Feed data

Call `AddValue` from a timer tick or background thread (it calls `Invalidate` internally, which is thread-safe):

```csharp
graph.AddValue(currentSpeedFloat);
```

Values are automatically trimmed to the control width so the queue never grows unboundedly.

### Clear

```csharp
graph.ClearValues();
```

---

## Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `LineColour` | `Color` | `Black` | Colour of the graph line, fill, and gradient |
| `Type` | `GraphType` | `Gradient` | `Line`, `Fill`, or `Gradient` |
| `PaddingHeight` | `float` | `0.8` | Fraction of graph height the peak occupies (0–1). `0.9` leaves a small margin at the top. |
| `ShowTextOverlay` | `bool` | `true` | Whether to draw the peak/average text in the top-left corner |
| `OverlayText` | `string` | `""` | Label prefix for the overlay (e.g. `"DB: "`) |
| `OverlayColour` | `Color` | `Red` | Colour of the overlay text and peak indicator line |
| `IndexIndicatorColour` | `Color` | `Black` | Colour of the index (fill progress) indicator line |
| `VerticalLineInterval` | `int` | `10` | Pixel interval between vertical grid lines; `0` disables the grid |
| `VerticalLineIntervalColour` | `Color` | `LightBlue` | Colour of the vertical grid lines (blended with parent background) |
| `EnableAntiAliasing` | `bool` | `true` | Whether to use `SmoothingMode.AntiAlias` during paint |

---

## Project structure

| File | Purpose |
|---|---|
| `Graphy\Graphy.cs` | All rendering logic, GDI caching, data queue |
| `Graphy\Graphy.Designer.cs` | Designer-generated init; calls `DisposeGdiResources()` on dispose |
| `Tester\MainForm.cs` | Simple test harness — button starts a timer that feeds random values |
| `Tester\MainForm.Designer.cs` | Two Graphy instances pre-configured with NetworkMonitor colours |

---

## Consumers

- **[NetworkMonitor](https://github.com/Carlosky5/NetworkMonitor)** — uses two Graphy instances (download in Green, upload in RoyalBlue) to display live network speed graphs. The compiled `Graphy.dll` is bundled in NetworkMonitor's `lib\` directory.
