# Ninja Hangman — Art Pack preview

This package contains the two approved end-of-game screen illustrations.

## Files
- `screen_victory.png` — approved victory artwork: joyful ninja, cherry blossoms, warm sunlight and Japanese landscape.
- `screen_defeat.png` — approved defeat artwork: seated, disappointed ninja in the matching Japanese landscape.

## Technical notes
- Both images are 1086 × 1448 px (3:4 portrait).
- Both are RGB PNGs without alpha transparency. They are full-bleed backgrounds, not transparent character sprites.
- Keep all dynamic text (secret word, result details, timer, buttons, replay/menu actions) in native MAUI controls. Do not bake UI text into these images.
- Preserve aspect ratio. On phone screens with a different ratio, prefer a deliberate crop/position rather than stretching.
- These are approved visual concepts exported as individual files; they are not yet integrated into the MAUI project or validated on an Android device.
