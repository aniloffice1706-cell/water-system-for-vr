# Changelog

All notable changes to this package are documented here.
This project adheres to [Semantic Versioning](https://semver.org/).

## [1.2.0]

### Added
- **Specular highlight toggle** — new `Enable Specular Highlight` option that removes the
  bright "white circle" sun glint (shader property `_SpecularEnabled`, plus
  `WaterSurfaceManager.SetSpecularEnabled(bool)` and a right-click **Toggle Specular Highlight**
  menu). Available on all three shaders.

### Changed
- The specular highlight is now **off by default** for a clean, flat water look; enable it
  for a glossy sun glint.

## [1.1.0]

### Added
- **Fog toggle** — new `Enable Fog` option (shader property `_FogEnabled`, plus
  `WaterSurfaceManager.SetFogEnabled(bool)` and a right-click **Toggle Fog** menu).
  Available on all three shaders.

### Changed
- Fog is now **off by default** for a cleaner "normal" water look; enable it for
  murky/underwater scenes.

## [1.0.0]

### Added
- Initial package release of the VR water system for Unity URP.
- Gerstner-wave shaders (`Water`, `Water_Advanced`, `Water_Simple`) driven by a real
  **wavelength** attribute (`k = 2π / wavelength`) with deep-water phase speed.
- Secondary wave train with its own `Secondary Wavelength`, decorrelated via `Wavelength Variation`.
- `WaterSurfaceManager`, `WaveTextureGenerator`, `WaterSetupHelper`, `WaterSceneSetup`, `WaterPresets`.
- Editor menu under **Tools → Water**.
- Calm "normal" indoor/apartment water as the default look.

### Fixed
- Material instances no longer leak into the scene in edit mode (`sharedMaterial` is used when not playing).
- Removed the URP Lit `CustomEditor` from the custom shaders, eliminating the
  `_MetallicGlossMap doesn't have a texture property` console spam.
