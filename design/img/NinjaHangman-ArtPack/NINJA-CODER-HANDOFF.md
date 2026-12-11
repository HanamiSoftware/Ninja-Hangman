# Ninja Hangman â€” MAUI integration handoff

## Current repository state
- `Ninja Hangman/MainPage.xaml` uses a native MAUI `Entry` for letter input. It disables spell check and text prediction; there is no 26-button keyboard grid.
- `Ninja Hangman/MainPage.xaml.cs` owns page orchestration, countdown, rendering, and submits Entry text to `SinglePlayerGame.Guess()`.
- `Ninja Hangman/Ninja Hangman.csproj` includes `Resources\Images\*` as `MauiImage`; no package is needed for the screen artwork.
- `screen_victory.png` and `screen_defeat.png` are integrated in `Ninja Hangman/Resources/Images/` and selected for the corresponding completed game states.

## Approved screen artwork
The original assets are stored in `Ninja Hangman/Resources/Images/` with their original filenames and PNG format. Use MAUI image resources with their filename, e.g. `screen_victory.png`.

## UI integration and verification status
1. `SinglePlayerGame` and `NinjaHangman.Domain` remain the source of game rules and state; the page does not duplicate Domain logic.
2. The page selects `screen_victory.png` for `RoundState.Won`, and `screen_defeat.png` for other completed states (loss or timeout).
3. Result artwork is displayed with MAUI `AspectFit`; dynamic result text, completed word, timer, error count, and the restart button remain native controls outside the image.
4. Letter entry uses the native MAUI `Entry` with spell check/text prediction disabled. Text is submitted through `SinglePlayerGame.Guess()`, cleared after each attempt, and refocused while the game remains active. The keyboard is not opened automatically at game start.
5. Build and Android runtime checks must be reported separately. Emulator visual/input behavior and win, errors-exhausted, timeout, and restart flows remain unverified until run on an emulator/device.

## Asset limitations
These two files are full-screen RGB backgrounds (1086 Ã— 1448), not transparent sprites. The mascot, logo, app icon, splash and six progression illustrations remain separate work items; do not derive them by cropping these two backgrounds.
