# Plugin.Maui.XTiltIndicator

**XPitchIndicator** is a MAUI control for displaying the device's tilt (pitch) in both horizontal and vertical axes. It supports two display modes: **Gauge** (semi-circular gauge / scrolling tape) and **Bars** (attitude-style bars), drawn in a clean, flat "precision instrument" style. Ideal for flight simulators, technical instruments, HUDs, or any app that needs to visualize device orientation.

---

![Overlay Screenshot](https://raw.githubusercontent.com/vankraster/Plugin.Maui.XTiltIndicator/refs/heads/master/demos/images/v1_1.png)



## What's new in 2.0

- New modern, professional look: flat design with hairline neutral scales, a single accent color and no glow effects.
- Neutral scale color that reads well on both light and dark backgrounds.
- Clear **level** state: when the device is within 0.5° of level, the center hub fills in and the readouts get an accent outline (the gauge caption switches from `ROLL` to `LEVEL`).
- Horizontal `Bars` mode redesigned as an attitude indicator: bar with center chevron, fixed level markers and a ±60° roll scale with a pointer.
- Horizontal `Gauge` mode: 5°/10°/30° graduations, an active arc from zero to the current value, a tapered needle and a large numeric readout.
- Vertical `Gauge` (tape) now shows the current value inside its readout window.
- Vertical `Bars` simplified to slim lines with a pivot ring.
- Numeric values no longer flicker between `-0.0` and `0.0` around zero.

---

## Features

- Supports **HorizontalPitch** and **VerticalPitch**, configured independently.
- Display modes: **Gauge**, **Bars** or **None** (hide that axis).
- Customizable accent color and zero/level reference color.
- Optional numeric display of the horizontal pitch value.
- Smooth motion with easing (`lerp`) for natural transitions.
- Built on **GraphicsView** for optimal performance.
- Uses the device accelerometer to calculate pitch angles.

---

## Installation

Install via NuGet:

```bash
dotnet add package Plugin.Maui.XTiltIndicator --version 2.0.0
```

---

## Configuration
Add UseXTiltIndicator() inside  MauiProgram >>> MauiApp CreateMauiApp()

```csharp
     public static MauiApp CreateMauiApp() {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseXTiltIndicator() //<<< This line
```


You can customize the control by setting its bindable properties in XAML or C#.

### Example XAML

```xml
<Grid BackgroundColor="White">
    <xctrls:XPitchIndicator
        HorizontalOptions="Fill"
        VerticalOptions="Fill"
        PitchColor="Red"
        PitchZeroColor="Lime"
        HorizontalPitch="Gauge"
        VerticalPitch="Gauge"
        ShowHorizontalPitchValue="False"/>
        
    <Label Text="Your content" HorizontalOptions="Center" />
</Grid>
```

### Example C# Usage

```csharp
using Plugin.Maui.XTiltIndicator;

var pitchIndicator = new XPitchIndicator
{
    HorizontalOptions = LayoutOptions.Fill,
    VerticalOptions = LayoutOptions.Fill,
    PitchColor = Colors.Red,
    PitchZeroColor = Colors.Lime,
    HorizontalPitch = TPitchType.Gauge,
    VerticalPitch = TPitchType.Gauge,
    ShowHorizontalPitchValue = false
};

var grid = new Grid { BackgroundColor = Colors.White };
grid.Children.Add(pitchIndicator);
grid.Children.Add(new Label 
{ 
    Text = "Your content", 
    HorizontalOptions = LayoutOptions.Center 
});

Content = grid;
```

---

### Bindable Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `PitchColor` | `Color` | `Lime` | Accent color for the moving parts (bars, needle, active arc, pointers) and the numeric values. Example: `#00d4ff`. |
| `PitchZeroColor` | `Color` | `Red` | Color of the fixed zero/level reference markers on the horizontal and vertical scales. Example: `#ff6b6b`. |
| `HorizontalPitch` | `TPitchType` | `Gauge` | Display mode for horizontal pitch. Options: `Gauge` (semi-circular gauge), `Bars` (attitude-style bar with roll scale) or `None`. |
| `VerticalPitch` | `TPitchType` | `Gauge` | Display mode for vertical pitch. Options: `Gauge` (scrolling tape with readout), `Bars` (two side bars) or `None`. |
| `ShowHorizontalPitchValue` | `bool` | `true` | Show the numeric horizontal pitch value (below the gauge hub, or as a badge under the bar in `Bars` mode). Set to `False` to hide. |

---

## Smooth Motion / Easing

The control applies a **linear interpolation (lerp)** to smooth the movement of the indicator when pitch values change. This creates a natural, analog-style motion, avoiding abrupt jumps from sensor updates.

---

## Notes

- On emulators, accelerometer values may not be exactly zero due to simulation offsets.
- Tested on Android, iOS, and Windows MAUI apps.
- For best results, test on a real device.

---

## License

MIT License. Free to use and modify.