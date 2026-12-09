# Projector target prototype

Standalone Windows WPF utility for first projector hardware checks. Requires the **.NET 8 SDK** and Windows.

From the repository root:
```powershell
dotnet run --project tools/ProjectorTarget/ProjectorTarget.csproj
```

Connect projector as an **extended display** in Windows, launch the tool, press **F11** for fullscreen and **S** to cycle screens. **1–8** selects a marker; arrow keys move it one screen pixel, or ten with Shift. **Esc** restores the window.

This is a visible calibration-target prototype only. It does **not** yet capture camera images, solve calibration interactively, save marker positions, or project corrected cut lines. Use a tape measure to verify screen scale and geometry before attempting cutting. The original WPF application source is still needed for integration.
