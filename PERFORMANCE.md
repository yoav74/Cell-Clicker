# Performance — Milestone 5

## Phone and setup
- **Phone:** Samsung Galaxy S25+ (SM-S936B)
- **Build:** Development Build, IL2CPP, ARM64, Profiler connected over USB
- **Tool:** Unity Profiler (CPU Usage in Hierarchy view, Rendering, Memory modules)
- **Moment measured:** Level screen, actively tapping the DNA Hive, at 350 DNA/sec (DNA total above 1,000). Before and after use the same phone, moment and tool.

## The problem (what the player sees)
While DNA is flowing, the game made a little garbage on every single frame. Garbage piles up until the garbage collector runs and pauses the game for it; on this phone that is hard to notice, but on a slower phone it shows up as a small hitch every few seconds, right while the player is tapping.

## The cause
`DnaCounterUI` rebuilt the DNA total text whenever the whole number of DNA changed. At 350 DNA/sec and 60 FPS that is about 5.8 DNA per frame, so the whole number changed every frame. But above 1,000 DNA the text shows a short form ("12.3K") that only changes every 100 DNA, about every 17 frames. In the other frames the game still formatted two new strings (the number, then the number + suffix) that came out the same as what was on screen: 2 allocations, 70 B, every frame, plus a TextMeshPro mesh rebuild.

## The fix
`NumberFormatter.DisplayedValue()` returns the number the text would show (12,345 → 12,300), using the same rounding as `Format()` but without making a string. `DnaCounterUI` compares that instead of the whole number and only rebuilds the text when it would actually look different. At 350 DNA/sec the "12.3K" text now changes about every 17 frames instead of every frame, and the frames in between make no garbage and no TextMeshPro rebuild. Below 1,000 DNA every whole number is shown, so the text still updates every frame there, as it should.

## Before and after

| Number | Before (frame 20774) | After (frame 22764) |
|---|---|---|
| **GC Alloc per frame** | **70 B (2 allocations)** | **0 B (0 allocations)** |
| CPU frame time (main thread) | 16.39 ms | 16.31 ms |
| GPU frame time | not reported by this phone (`--ms`) | not reported (`--ms`) |
| SetPass calls | 23 | 21 |
| Draw calls | 31 | 30 |
| Triangles / vertices | 495 / 991 | 415 / 831 |
| Texture memory | 41.0 MB (91 textures) | 41.0 MB (91 textures) |
| Managed heap (in use / reserved) | 5.3 / 6.1 MB | 3.9 / 4.5 MB |
| Total used memory (tracked) | 203.6 MB | 200.1 MB |

**Reading the numbers**
- The fix targeted garbage, and GC Alloc went from 70 B to **0 B** per frame: the slides' rule for gameplay. The managed heap also shrank (5.3 → 3.9 MB in use) because less garbage is waiting to be collected.
- Frame time barely moves, and it shouldn't: most of the 16.3 ms is VSync, the game waiting for the 60 FPS cap. The real work is a few ms, so the game already fits the 16.7 ms budget on this phone. The win is no GC pauses, not a shorter frame.
- Draw calls and triangles change a little between the two frames because the tap effects on screen (popups, burst pieces) are never exactly the same; the fix doesn't touch rendering.
- Texture memory is 41 MB although the game imports only two textures (the rest of the art is drawn in code). Most of it is Unity's own textures, the font atlases and render targets; a Memory Profiler snapshot would be the next step to split it up.

## Textures for Android
Almost all of the art is drawn in code at start-up (`ProceduralSprites`, small RGBA32 textures from 64x64 to 256x256), and the fonts' atlases live inside their TMP font assets. Only **two textures are imported** into the project, so these are the biggest ones:

| Texture | Size | Max Size (Android) | Android override | Mipmaps |
|---|---|---|---|---|
| `TextMesh Pro/Sprites/EmojiOne.png` | 512x512 | **512** (its real size) | **ASTC 4x4** | on → **off** (UI sprite, always shown at about its own size) |
| `Game/Art/Icons/App Icon.png` | 1024x1024 | kept as it was | none, on purpose | off |

ASTC 4x4 instead of 6x6: the emoji sheet is a grid of 128-pixel cells, and 4 divides 128 exactly, so no compression block mixes two neighbouring emoji.

The App Icon is left uncompressed on purpose. We tried an ASTC override on it and the app icon disappeared: Unity builds the launcher icons from this texture, and that failed once it was compressed. It is also never loaded while the game runs (Android shows the launcher icon), so it costs no memory on the phone.

## Screenshots
**Before** (frame 20774: CPU Usage, Rendering, Memory):

![Profiler before](docs/screenshots/performance/before.png)

**After** (frame 22764: CPU Usage, Rendering, Memory):

![Profiler after](docs/screenshots/performance/after.png)
