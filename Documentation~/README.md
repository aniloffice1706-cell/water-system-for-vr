# Realistic Water Shader System - Documentation

## Overview
This is a professional-grade, reusable water shader system for Unity that creates realistic water with foggy underwater effects. Perfect for VR applications, games, and interactive experiences.

## Features
✅ **Realistic Wave Animation** - Dual-layer Gerstner wave simulation for natural water surface movement
✅ **Fresnel Effect** - Realistic surface reflection and transparency based on viewing angle
✅ **Normal Mapping** - Procedurally generated wave normal maps for surface detail
✅ **Foam System** - Dynamic foam on water surface peaks
✅ **Underwater Fog** - Configurable fog density with depth-based color blending
✅ **Specular Highlights** - Realistic light reflections on water surface
✅ **Fully Reusable** - Easy to apply to any plane or custom mesh
✅ **VR Optimized** - Efficient shader for VR headsets

## Shader Properties Breakdown

### Water Colors
- **Shallow Water Color**: The color of water in shallow areas (default: cyan-blue)
- **Deep Water Color**: The color of water in deep areas (default: dark blue)
- **Fog Color**: The color used for underwater fog effects (default: blue-green)
- **Surface Color**: The color at the water surface for Fresnel reflection

### Surface Properties
- **Normal Map**: Texture for water surface detail (auto-generated if not provided)
- **Normal Scale**: Intensity of the normal map effect (1.0 = standard)
- **Smoothness**: How shiny the water surface is (0.0 = rough, 1.0 = mirror-like)
- **Metallic**: Metallic appearance of the water (typically 0.3)

### Wave Animation
- **Wave Amplitude**: Steepness/height of the primary waves (0.1 - 0.5 recommended)
- **Wave Frequency**: Legacy detail multiplier (Gerstner waves are now driven by Wavelength)
- **Wave Speed**: How fast waves animate (0.5 - 2.0 recommended)
- **Wave Direction**: The direction waves travel (e.g., right or forward)
- **Wavelength**: Distance between primary wave crests in world units. Drives the wavenumber `k = 2π / Wavelength`, so smaller values = tighter, choppier waves; larger = long rolling swells.
- **Wavelength Variation**: Decorrelates the secondary wave train from the primary so crests don't line up (0 = identical spacing, higher = more contrast). The secondary wave's effective wavelength is `Secondary Wavelength × (1 + Wavelength Variation)`.

### Secondary Wave
- **Secondary Wave Amplitude**: Steepness/height of secondary waves for complexity
- **Secondary Wave Frequency**: Legacy detail multiplier (now driven by Secondary Wavelength)
- **Secondary Wave Speed**: Animation speed of secondary waves
- **Secondary Wave Direction**: Direction of secondary waves (perpendicular to primary)
- **Secondary Wavelength**: Crest spacing of the secondary wave train. Combined with Wavelength Variation to keep the two wave trains from synchronizing.

### Fresnel & Reflection
- **Fresnel Power**: Controls how quickly water becomes reflective at angles (3-8 recommended)
- **Fresnel Strength**: Overall intensity of the Fresnel effect (0.3-0.8 recommended)
- **Reflection Intensity**: How much reflection/specular light to show

### Fog & Depth
- **Enable Fog**: Master toggle for the underwater fog tint. Off by default for clean "normal" water — turn it on for murky/underwater looks. (Shader property `_FogEnabled`; also `WaterSurfaceManager.SetFogEnabled(bool)` and the component's right-click **Toggle Fog**.)
- **Depth Distance**: Controls how depth color blending occurs (3-10 recommended)
- **Fog Density**: Overall fog thickness underwater (0.2-0.5 recommended)
- **Fog Falloff**: How fog transitions based on depth
- **Underwater Fog Density**: Fog intensity when underwater (0.3-0.7 recommended)

### Foam
- **Foam Intensity**: How much foam is visible (0.2-0.5 recommended)
- **Foam Distance**: Threshold for foam visibility (0.3-0.7)
- **Foam Tiling**: How many times foam pattern repeats (1-4 recommended)

### Specular
- **Enable Specular Highlight**: Master toggle for the bright specular reflection (the "white circle" where the light hits the water). Off by default for a flat, clean look — turn it on for a glossy sun glint. (Shader property `_SpecularEnabled`; also `WaterSurfaceManager.SetSpecularEnabled(bool)` and the component's right-click **Toggle Specular Highlight**.)
- **Specular Color**: Color of light reflections (typically white)
- **Specular Intensity**: Brightness of specular highlights
- **Specular Range**: Sharpness of specular highlights (16-64 recommended)

## Scripts Included

### 1. **WaveTextureGenerator.cs**
Generates procedural normal and foam textures at runtime.

**Purpose**: Provides realistic wave surface detail without requiring external texture files.

**Public Methods**:
- `GenerateWaveTextures()` - Creates normal map and foam texture
- `NormalMapTexture` - Get the generated normal map
- `FoamTexture` - Get the generated foam texture

### 2. **WaterSurfaceManager.cs**
Main manager for all water shader properties. Allows real-time tweaking of all parameters.

**Purpose**: Provides an easy interface to control water appearance through Inspector or code.

**Public Methods**:
- `UpdateMaterialProperties()` - Updates shader with current properties
- `SetWaveProperties(float amplitude, float frequency, float speed)` - Quick wave control
- `SetWaterColors(Color shallow, Color deep, Color fog)` - Quick color control
- `SetFogProperties(float density, float falloff, float underwaterDensity)` - Quick fog control
- `ResetToDefaults()` - Reset to default settings

### 3. **WaterSetupHelper.cs**
One-click setup script for any game object with a Renderer.

**Purpose**: Quickly configure any plane or mesh to use the water shader.

**Features**:
- Auto-setup on scene load
- Procedural texture generation
- Automatic script attachment
- Context menu setup option

## How to Use

### Quick Setup (Easiest Method)

1. **Select the water plane** in your scene (the "Plane" object in waterforir.unity)
2. **Add the WaterSetupHelper component**:
   - In Inspector: Add Component → Search "WaterSetupHelper"
   - Attach it to your water object
3. **Right-click on WaterSetupHelper component** → "Setup Water Shader"
4. **Done!** The water shader is now applied

### Manual Setup

1. **Select your water object**
2. **Add WaterSetupHelper component** from Scripts/Water
3. **Inspector Settings**:
   - Enable "Auto Setup On Start" if you want automatic setup
   - Enable "Use Procedural Textures" for auto-generated normal maps
4. **Adjust WaterSurfaceManager parameters** in the Inspector to customize appearance

### Customizing Water Appearance

All parameters are exposed in the **WaterSurfaceManager** Inspector:

**For Calm Water**:
- Wave Amplitude: 0.1
- Wave Frequency: 0.5
- Wave Speed: 0.3

**For Turbulent Water**:
- Wave Amplitude: 0.5
- Wave Frequency: 2.0
- Wave Speed: 2.0

**For Clear Ocean**:
- Deep Color: (0, 0.3, 0.6)
- Fog Density: 0.1
- Underwater Fog Density: 0.2

**For Murky Water**:
- Deep Color: (0.1, 0.15, 0.2)
- Fog Density: 0.8
- Underwater Fog Density: 0.9

## Runtime Control (C#)

```csharp
// Get the water surface manager
WaterSurfaceManager waterManager = waterPlane.GetComponent<WaterSurfaceManager>();

// Adjust wave properties
waterManager.SetWaveProperties(amplitude: 0.4f, frequency: 1.5f, speed: 1.2f);

// Change colors
Color shallow = new Color(0f, 0.7f, 0.8f);
Color deep = new Color(0f, 0.2f, 0.5f);
Color fog = new Color(0.1f, 0.4f, 0.6f);
waterManager.SetWaterColors(shallow, deep, fog);

// Adjust fog
waterManager.SetFogProperties(density: 0.5f, falloff: 1f, underwaterDensity: 0.7f);

// Update to apply changes
waterManager.UpdateMaterialProperties();
```

## Performance Optimization

- **Desktop**: All features enabled - high quality
- **Mobile**: Reduce wave complexity, disable procedural textures, use lower resolution
- **VR**: Use medium quality settings, enable single-pass stereo rendering

## Troubleshooting

### Water appears black/invisible
- Check if shader was compiled successfully (no shader errors in console)
- Verify material is assigned to the renderer
- Ensure RenderPipeline is set to Universal (URP)

### Waves not moving
- Check if `_WaveSpeed` is greater than 0
- Verify the water object's scale isn't 0
- Check shader compilation for errors

### Material looks flat/no detail
- Increase `_NormalScale` value
- Enable `WaveTextureGenerator` component
- Check if normal map texture is assigned

### Performance issues
- Reduce `textureResolution` in WaveTextureGenerator
- Decrease `_WaveFrequency` and `_WaveFrequency2`
- Disable procedural texture generation for static water
- Use lower poly plane for water mesh

## File Structure

```
Assets/
├── Shaders/
│   └── Water.shader                 # Main water shader
├── Scripts/
│   └── Water/
│       ├── WaveTextureGenerator.cs   # Procedural texture generation
│       ├── WaterSurfaceManager.cs    # Property management
│       └── WaterSetupHelper.cs       # One-click setup
└── Materials/
    └── (Water materials will be created here)
```

## Advanced Usage

### Creating different water types

**Ocean Water**:
```
Shallow Color: (0.0, 0.6, 0.8)
Deep Color: (0.0, 0.1, 0.4)
Smoothness: 0.9
Wave Speed: 1.5
```

**River Water**:
```
Shallow Color: (0.1, 0.5, 0.5)
Deep Color: (0.05, 0.2, 0.2)
Wave Direction: Forward only
Secondary Wave Amplitude: 0.05
```

**Swamp/Murky Water**:
```
Shallow Color: (0.3, 0.35, 0.2)
Deep Color: (0.1, 0.1, 0.05)
Fog Density: 0.9
Metallic: 0.1
Smoothness: 0.3
```

## VR-Specific Recommendations

1. **Reduce texture resolution** to 256 for better performance
2. **Use single-pass stereo rendering** in camera settings
3. **Optimize wave frequencies** (not too high for mobile VR)
4. **Enable LOD** for distant water objects
5. **Test on target hardware** (Oculus Quest, Valve Index, etc.)

## License & Support

This water shader system is designed for professional use in game development, architectural visualization, VR experiences, and educational projects.

For questions or improvements, refer to the inline code documentation.

---

**Created**: 2026
**Shader Model**: 4.5+
**Pipeline**: Universal Render Pipeline (URP)
**Platforms**: PC, Mobile, VR
