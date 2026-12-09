# Calibration smoke tests

Requires .NET 8 SDK. Run from the repository root:

```sh
dotnet run --project tests/CalibrationSmokeTests/CalibrationSmokeTests.csproj
```

Tests four-point mapping, eight-point perspective fitting and reported errors, and rejection of collinear markers. No external NuGet packages are needed. These are synthetic math tests, **not** projector/camera hardware validation.
