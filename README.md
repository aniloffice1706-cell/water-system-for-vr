# Water System for VR

Self-contained, VR-friendly stylized water for **Unity URP**. Gerstner-wave surface shaders
driven by a real **wavelength** attribute, procedurally generated normal/foam textures (zero
asset dependencies), runtime tweaking via `WaterSurfaceManager`, and ready-made presets.

Ships tuned for calm **"normal" indoor / apartment water** out of the box — swap in a preset for
oceans, rivers, swamps, and more.

## Requirements

- Unity **2021.3** or newer
- **Universal Render Pipeline (URP)** installed and active (the shaders target URP)

## Installation (Unity Package Manager)

**Window → Package Manager → + → Add package from git URL…** then paste:

```
https://github.com/aniloffice1706-cell/water-system-for-vr.git
```

To pin a version, append a tag:

```
https://github.com/aniloffice1706-cell/water-system-for-vr.git#1.2.0
```

Or add it directly to `Packages/manifest.json`:

```json
"com.aniloffice1706.water-system-vr": "https://github.com/aniloffice1706-cell/water-system-for-vr.git#1.2.0"
```

## Quick start

1. Create a flat mesh (e.g. **GameObject → 3D Object → Plane**).
2. Add the **`WaterSetupHelper`** component — it assigns the water material, generates the
   procedural textures, and adds `WaterSurfaceManager` automatically.
3. Tweak the look in the `WaterSurfaceManager` inspector, or right-click the component and choose
   **Apply Normal (Calm) Water** to restore the calm apartment defaults.

Editor shortcuts live under **Tools → Water** (create a water plane, set up on selected, VR-optimized settings).

## What's included

- `Runtime/Shaders/Water.shader` — realistic Gerstner water (primary + secondary wave trains)
- `Runtime/Shaders/Water_Advanced.shader` — adds caustics
- `Runtime/Shaders/Water_Simple.shader` — lightweight sine-wave water for low-end / mobile VR
- `WaterSurfaceManager` — live control of all material properties
- `WaveTextureGenerator` — procedural normal + foam maps (no texture assets needed)
- `WaterPresets` — Ocean, Calm, Swamp, River, Tropical, Underground Lake
- `WaterSetupHelper` / `WaterSceneSetup` — one-click setup

## Wave model

Waves are physically parameterised by **wavelength** (crest-to-crest distance). Each shader derives
the wavenumber `k = 2π / wavelength` and a deep-water phase speed `c = √(9.8 / k)`. The secondary
wave train is decorrelated via `Wavelength Variation` so crests don't visibly tile.

See `Documentation~/` for the full property reference and tuning guide.

## License

MIT — see [LICENSE.md](LICENSE.md).
