# 01-android-target-fix: align Android target framework and dependencies

The Android project is still configured with a legacy `netcoreapp3.1-android` target alongside the `net10.0-android` value, which creates a package-restore mismatch and prevents the project reference from resolving. The shared library project is already on .NET 10, so the fix is to align the Android project to the same MAUI runtime and refresh the `Microsoft.Extensions.Logging.Debug` package to the supported .NET 10 version.

**Done when**: the Android project targets `net10.0-android` with no conflicting `TargetFrameworks` entry, both project references resolve cleanly, and `dotnet build` on the Android project succeeds without dependency restore errors.
