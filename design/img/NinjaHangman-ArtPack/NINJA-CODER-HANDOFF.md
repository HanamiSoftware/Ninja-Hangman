# Ninja Hangman — MAUI integration handoff

## Current repository state inspected
- `Ninja Hangman/MainPage.xaml` currently renders a simple vertical game panel and a generated 26-button keyboard.
- `Ninja Hangman/MainPage.xaml.cs` owns the page orchestration, countdown timer, rendering, and current keyboard event handling.
- `Ninja Hangman/Ninja Hangman.csproj` already includes `Resources\Images\*` as `MauiImage`; no package is needed for these PNGs.

## Approved screen artwork
Copy these files into `Ninja Hangman/Resources/Images/`:
- `screen_victory.png`
- `screen_defeat.png`

Use MAUI image resources with their filename without extension, e.g. `screen_victory`.

## UI integration requirements
1. Keep `SinglePlayerGame` and `NinjaHangman.Domain` as the sole source of game rules/state. Do not duplicate game logic in the page.
2. Use `screen_victory.png` when the Domain state is `Won`; use `screen_defeat.png` when the round is lost or times out.
3. Layer dynamic text and native controls over/around the artwork. Do not hard-code the secret word or result message into the image.
4. Preserve the 3:4 artwork aspect ratio. Do not stretch it; choose a deliberate crop/fit behavior for phone aspect ratios and verify on the Android emulator.
5. The current XAML still contains `KeyboardLayout` and the code-behind generates 26 letter buttons. The agreed direction is the native smartphone keyboard: replace the on-screen alphabet grid with a single-letter input control, disable autocorrect/suggestions, submit one valid letter per entry, clear it after each attempt, and keep input available for consecutive guesses without requiring repeated taps. Do not open the keyboard automatically at game start.
6. Keep timer, pattern, remaining errors, result message, and restart behavior readable while the native keyboard is open.
7. Use the existing result state to select the image. Do not change Domain rules or add dependencies.
8. Verify build and a full win/loss flow on Android. Report exactly what was tested; do not claim a device build if only static inspection was performed.

## Asset limitations
These two files are full-screen RGB backgrounds (1086 × 1448), not transparent sprites. The mascot, logo, app icon, splash and six progression illustrations remain separate work items; do not derive them by cropping these two backgrounds.
