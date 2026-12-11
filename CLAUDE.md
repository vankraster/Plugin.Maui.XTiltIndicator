# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`Plugin.Maui.XTiltIndicator` is a .NET 10 MAUI library (published to NuGet) that provides `XPitchIndicator`, a `GraphicsView` control that draws the device's tilt from accelerometer data. It has two display modes, `Gauge` and `Bars`, set separately for the horizontal and vertical axes. There are no tests.

## Layout

- `src/Plugin.Maui.XTiltIndicator/Plugin.Maui.XTiltIndicator.sln`: the library only.
- `demos/Plugin.Maui.XTiltIndicator.Sample.sln`: the sample app plus the library, linked by a `ProjectReference`. Open this one to try changes.
- `src/.../Plugin.Maui.XTiltIndicator/readme.md` is the NuGet package readme (`PackageReadmeFile`) and the only README. Keep its install version and bindable-property table in step with the code.

## Commands

Run these from the repo root. On non-Windows hosts the Windows target framework is left out automatically.

```bash
# Build the library (GeneratePackageOnBuild=true, so this also produces the .nupkg/.snupkg)
dotnet build src/Plugin.Maui.XTiltIndicator/Plugin.Maui.XTiltIndicator/Plugin.Maui.XTiltIndicator.csproj -c Release

# Build/run the sample on one target
dotnet build demos/Plugin.Maui.XTiltIndicator.Sample/Plugin.Maui.XTiltIndicator.Sample.csproj -f net10.0-windows10.0.19041.0
dotnet build demos/Plugin.Maui.XTiltIndicator.Sample/Plugin.Maui.XTiltIndicator.Sample.csproj -f net10.0-android -t:Run
```

Targets: `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, and `net10.0-windows10.0.19041.0` when building on Windows. Tizen is commented out.

## Architecture

The data flows through three layers:

1. **`Services/PitchService`** (`IPitchService`) is registered as a **singleton** by `UseXTiltIndicator()` (`Extensions/XTiltIndicatorExtensions.cs`). It subscribes to `Accelerometer` and throttles readings to about 60 FPS. It then applies an adaptive low-pass filter: `BaseAlpha` normally, `FastAlpha` when the change exceeds `ChangeThreshold`. It computes:
   - horizontal pitch (`atan2`), whose formula depends on `DeviceDisplay.MainDisplayInfo.Orientation` (portrait vs landscape);
   - a vertical tilt angle θ, sent as `PitchLeft = θ` and `PitchRight = -θ`.
   A deadband (`DeadbandThreshold`) drops tiny changes, and the result is raised as `PitchAngleChangedEvent` (`Models/PitchEventArgs`).
2. **`XPitchIndicator`** (public control) gets `IPitchService` in its constructor from `Application.Current.Handler` (the DI container). It throws if `UseXTiltIndicator()` was not called. It starts the accelerometer in `OnParentSet` and smooths the incoming values again with a `Lerp` (0.15) before calling `Invalidate()`. It also sets the bar X positions (10% padding) in `OnSizeAllocated`.
3. **`Internal/PitchDrawable`** (`IDrawable`, internal) does all the drawing in `Draw`, branching on `HorizontalPitch`/`VerticalPitch` (`TPitchType`: `None`, `Bars`, `Gauge`).

Things to know when changing the control:
- Each bindable property on `XPitchIndicator` forwards its value to the matching property on `PitchDrawable` through its `propertyChanged` callback. A new visual property needs both: the `BindableProperty` with its callback, and a property on the drawable. Add it to the `OnPropertyChanged` invalidate list too.
- Because the service is a singleton, every `XPitchIndicator` instance shares one accelerometer subscription. Nothing calls `StopAccelerometer()` and the control never unsubscribes from the event, so watch for lifetime and leak issues when editing.
- Many code comments are in Romanian.

## Release

Bump `<Version>` and `<ApplicationDisplayVersion>` in the library `.csproj`, along with the version in `readme.md`'s `dotnet add package` line. Commits are labelled by version (e.g. `v.1.1`).
